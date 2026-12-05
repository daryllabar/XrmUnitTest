using System;
using Microsoft.Xrm.Sdk;

#if NET
namespace DataverseUnitTest
#else
namespace DLaB.Xrm.Test
#endif
{
    /// <summary>
    /// Wraps an IPluginExecutionContext that doesn't implement IPluginExecutionContext7, delegating all base members to the wrapped context,
    /// and returning default values (derived from the wrapped context where possible) for the IPluginExecutionContext2-7 members.
    /// </summary>
    internal class PluginExecutionContextLatestWrapper : IPluginExecutionContext7
    {
        /// <summary>
        /// The wrapped context.
        /// </summary>
        public IPluginExecutionContext Context { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PluginExecutionContextLatestWrapper"/> class.
        /// </summary>
        /// <param name="context">The context to wrap.</param>
        public PluginExecutionContextLatestWrapper(IPluginExecutionContext context)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
        }

        #region IPluginExecutionContext

        public int Stage => Context.Stage;
        public IPluginExecutionContext? ParentContext => Context.ParentContext == null
            ? null
            : Context.ParentContext as IPluginExecutionContext7 ?? new PluginExecutionContextLatestWrapper(Context.ParentContext);

        #endregion IPluginExecutionContext

        #region IExecutionContext

        public int Mode => Context.Mode;
        public int IsolationMode => Context.IsolationMode;
        public int Depth => Context.Depth;
        public string MessageName => Context.MessageName;
        public string PrimaryEntityName => Context.PrimaryEntityName;
        public Guid? RequestId => Context.RequestId;
        public string SecondaryEntityName => Context.SecondaryEntityName;
        public ParameterCollection InputParameters => Context.InputParameters;
        public ParameterCollection OutputParameters => Context.OutputParameters;
        public ParameterCollection SharedVariables => Context.SharedVariables;
        public Guid UserId => Context.UserId;
        public Guid InitiatingUserId => Context.InitiatingUserId;
        public Guid BusinessUnitId => Context.BusinessUnitId;
        public Guid OrganizationId => Context.OrganizationId;
        public string OrganizationName => Context.OrganizationName;
        public Guid PrimaryEntityId => Context.PrimaryEntityId;
        public EntityImageCollection PreEntityImages => Context.PreEntityImages;
        public EntityImageCollection PostEntityImages => Context.PostEntityImages;
        public EntityReference OwningExtension => Context.OwningExtension;
        public Guid CorrelationId => Context.CorrelationId;
        public bool IsExecutingOffline => Context.IsExecutingOffline;
        public bool IsOfflinePlayback => Context.IsOfflinePlayback;
        public bool IsInTransaction => Context.IsInTransaction;
        public Guid OperationId => Context.OperationId;
        public DateTime OperationCreatedOn => Context.OperationCreatedOn;

        #endregion IExecutionContext

        #region IPluginExecutionContext2

        public Guid UserAzureActiveDirectoryObjectId => (Context as IPluginExecutionContext2)?.UserAzureActiveDirectoryObjectId ?? Guid.Empty;
        public Guid InitiatingUserAzureActiveDirectoryObjectId => (Context as IPluginExecutionContext2)?.InitiatingUserAzureActiveDirectoryObjectId ?? Guid.Empty;
        public Guid InitiatingUserApplicationId => (Context as IPluginExecutionContext2)?.InitiatingUserApplicationId ?? Guid.Empty;
        public Guid PortalsContactId => (Context as IPluginExecutionContext2)?.PortalsContactId ?? Guid.Empty;
        public bool IsPortalsClientCall => (Context as IPluginExecutionContext2)?.IsPortalsClientCall ?? false;

        #endregion IPluginExecutionContext2

        #region IPluginExecutionContext3
        
        public Guid AuthenticatedUserId => (Context as IPluginExecutionContext3)?.AuthenticatedUserId ?? Context.UserId;

        #endregion IPluginExecutionContext3

        #region IPluginExecutionContext4

        public EntityImageCollection[] PreEntityImagesCollection => (Context as IPluginExecutionContext4)?.PreEntityImagesCollection ?? [Context.PreEntityImages];
        public EntityImageCollection[] PostEntityImagesCollection => (Context as IPluginExecutionContext4)?.PostEntityImagesCollection ?? [Context.PostEntityImages];

        #endregion IPluginExecutionContext4

        #region IPluginExecutionContext5

        public string InitiatingUserAgent => (Context as IPluginExecutionContext5)?.InitiatingUserAgent ?? string.Empty;

        #endregion IPluginExecutionContext5

        #region IPluginExecutionContext6

        public string EnvironmentId => (Context as IPluginExecutionContext6)?.EnvironmentId ?? Context.OrganizationId.ToString();
        public Guid TenantId => (Context as IPluginExecutionContext6)?.TenantId ?? Guid.Empty;

        #endregion IPluginExecutionContext6

        #region IPluginExecutionContext7

        public bool IsApplicationUser => false;

        #endregion IPluginExecutionContext7
    }
}
