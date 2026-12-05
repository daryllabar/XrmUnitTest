using System;
using System.Diagnostics;
using System.Linq;
using DLaB.Xrm.Plugin;
using Microsoft.Xrm.Sdk;

#if NET
namespace DataverseUnitTest
#else
namespace DLaB.Xrm.Test
#endif
{
    /// <summary>
    /// 
    /// </summary>
    [DebuggerDisplay("{DebugInfo}")]
    public class FakePluginExecutionContext : FakeExecutionContext, IPluginExecutionContext7, IServiceFaked<IPluginExecutionContext>, IFakeService, ICloneable
    {
        /// <summary>
        /// Gets or sets the stage.
        /// </summary>
        /// <value>
        /// The stage.
        /// </value>
        public int Stage { get; set; }
        /// <summary>
        /// Gets or sets the parent context.
        /// </summary>
        /// <value>
        /// The parent context.
        /// </value>
        public IPluginExecutionContext? ParentContext { get; set; }

        /// <summary>
        /// Gets the parent context as an IPluginExecutionContext7, wrapping it if it doesn't already implement the interface.
        /// </summary>
        public IPluginExecutionContext7? ParentContextLatest => ParentContext == null
            ? null
            : ParentContext as IPluginExecutionContext7 ?? new PluginExecutionContextLatestWrapper(ParentContext);

        private EntityImageCollection[]? _preEntityImagesCollection;
        /// <summary>
        /// Gets or sets the pre entity images collection.  Defaults to an array containing the PreEntityImages if not set.
        /// </summary>
        public EntityImageCollection[] PreEntityImagesCollection
        {
            get => _preEntityImagesCollection ?? [PreEntityImages];
            set => _preEntityImagesCollection = value;
        }

        private EntityImageCollection[]? _postEntityImagesCollection;
        /// <summary>
        /// Gets or sets the post entity images collection.  Defaults to an array containing the PostEntityImages if not set.
        /// </summary>
        public EntityImageCollection[] PostEntityImagesCollection
        {
            get => _postEntityImagesCollection ?? [PostEntityImages];
            set => _postEntityImagesCollection = value;
        }

        private string DebugInfo => $"Message: {MessageName}, Entity: {PrimaryEntityName}, Stage: {Stage}, Depth: {Depth}, ParentContexts {this.GetParentContexts().Count()}";

        /// <summary>
        /// Initializes a new instance of the <see cref="FakePluginExecutionContext"/> class.
        /// </summary>
        public FakePluginExecutionContext()
        {
            // Default to most Common, which I'm guessing is Pre Operation Update
            Stage = (int) PipelineStage.PreOperation;
            MessageName = "Update";
            IsolationMode = (int)DLaB.Xrm.Plugin.IsolationMode.Sandbox;
        }

        #region Clone

        /// <summary>
        /// Clones this instance.
        /// </summary>
        /// <returns></returns>
        public new FakePluginExecutionContext Clone()
        {
            var clone = (FakePluginExecutionContext) MemberwiseClone();
            CloneReferenceValues(clone);
            clone._preEntityImagesCollection = CloneImagesCollection(_preEntityImagesCollection);
            clone._postEntityImagesCollection = CloneImagesCollection(_postEntityImagesCollection);
            if (ParentContext is ICloneable parent)
            {
                clone.ParentContext = (IPluginExecutionContext)parent.Clone();
            }
            return clone;
        }

        private static EntityImageCollection[]? CloneImagesCollection(EntityImageCollection[]? source)
        {
            return source?.Select(images =>
            {
                var copy = new EntityImageCollection();
                copy.AddRange(images);
                return copy;
            }).ToArray();
        }

        object ICloneable.Clone()
        {
            return Clone();
        }        

        #endregion Clone
    }
}
