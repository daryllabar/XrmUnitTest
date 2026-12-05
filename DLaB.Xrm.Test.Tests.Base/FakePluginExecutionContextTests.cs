using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Xrm.Sdk;
#if NET
using DataverseUnitTest;
using DataverseUnitTest.Builders;
#else
using DLaB.Xrm.Test.Builders;
#endif

namespace DLaB.Xrm.Test.Tests
{
    [TestClass]
    public class FakePluginExecutionContextTests
    {
        [TestMethod]
        public void FakePluginExecutionContext_Should_ImplementIPluginExecutionContext7()
        {
            IPluginExecutionContext context = new FakePluginExecutionContext();
            Assert.IsInstanceOfType(context, typeof(IPluginExecutionContext7));
        }

        [TestMethod]
        public void FakePluginExecutionContext_Defaults_Should_BeDerivedFromExistingValues()
        {
            var orgId = Guid.NewGuid();
            var context = new FakePluginExecutionContext { OrganizationId = orgId };

            Assert.AreEqual(context.UserId, context.AuthenticatedUserId);
            Assert.AreEqual(orgId.ToString(), context.EnvironmentId);
            Assert.AreEqual(1, context.PreEntityImagesCollection.Length);
            Assert.AreSame(context.PreEntityImages, context.PreEntityImagesCollection[0]);
            Assert.AreEqual(1, context.PostEntityImagesCollection.Length);
            Assert.AreSame(context.PostEntityImages, context.PostEntityImagesCollection[0]);
            Assert.AreEqual(Guid.Empty, context.TenantId);
            Assert.AreEqual(string.Empty, context.InitiatingUserAgent);
            Assert.IsFalse(context.IsApplicationUser);
            Assert.IsFalse(context.IsPortalsClientCall);

            var userId = Guid.NewGuid();
            context.UserId = userId;
            Assert.AreEqual(userId, context.AuthenticatedUserId, "AuthenticatedUserId should track UserId until explicitly set.");
        }

        [TestMethod]
        public void PluginExecutionContextBuilder_FluentMethods_Should_SetV7Values()
        {
            var authId = Guid.NewGuid();
            var aadId = Guid.NewGuid();
            var initAadId = Guid.NewGuid();
            var appId = Guid.NewGuid();
            var contactId = Guid.NewGuid();
            var tenantId = Guid.NewGuid();
            var pre = new EntityImageCollection();
            var post = new EntityImageCollection();

            var context = (IPluginExecutionContext7)new PluginExecutionContextBuilder()
                .IsApplicationUser(true)
                .IsPortalsClientCall(true)
                .WithAuthenticatedUserId(authId)
                .WithEnvironmentId("env")
                .WithInitiatingUserAgent("agent")
                .WithInitiatingUserApplicationId(appId)
                .WithInitiatingUserAzureActiveDirectoryObjectId(initAadId)
                .WithPortalsContactId(contactId)
                .WithPreEntityImagesCollection(pre)
                .WithPostEntityImagesCollection(post)
                .WithTenantId(tenantId)
                .WithUserAzureActiveDirectoryObjectId(aadId)
                .Build();

            Assert.IsTrue(context.IsApplicationUser);
            Assert.IsTrue(context.IsPortalsClientCall);
            Assert.AreEqual(authId, context.AuthenticatedUserId);
            Assert.AreEqual("env", context.EnvironmentId);
            Assert.AreEqual("agent", context.InitiatingUserAgent);
            Assert.AreEqual(appId, context.InitiatingUserApplicationId);
            Assert.AreEqual(initAadId, context.InitiatingUserAzureActiveDirectoryObjectId);
            Assert.AreEqual(contactId, context.PortalsContactId);
            Assert.AreEqual(1, context.PreEntityImagesCollection.Length);
            Assert.AreEqual(1, context.PostEntityImagesCollection.Length);
            Assert.AreEqual(tenantId, context.TenantId);
            Assert.AreEqual(aadId, context.UserAzureActiveDirectoryObjectId);
        }

        [TestMethod]
        public void FakePluginExecutionContext_ParentContext_Should_ReturnAssignedInstance()
        {
            var parent = new NonV7PluginExecutionContext();
            var context = new FakePluginExecutionContext { ParentContext = parent };

            Assert.AreSame<object?>(parent, context.ParentContext);
        }

        [TestMethod]
        public void FakePluginExecutionContext_ParentContext7_GivenNonV7Parent_Should_Wrap()
        {
            var userId = Guid.NewGuid();
            var parent = new NonV7PluginExecutionContext { UserId = userId, MessageName = "Create" };
            var context = new FakePluginExecutionContext { ParentContext = parent };

            var parent7 = context.ParentContextLatest;

            Assert.IsNotNull(parent7);
            Assert.AreNotSame<object?>(parent, parent7);
            Assert.AreEqual("Create", parent7!.MessageName);
            Assert.AreEqual(userId, parent7.AuthenticatedUserId);
            Assert.IsFalse(parent7.IsApplicationUser);
        }

        [TestMethod]
        public void FakePluginExecutionContext_ParentContext7_GivenV7Parent_Should_ReturnSameInstance()
        {
            var parent = new FakePluginExecutionContext();
            var context = new FakePluginExecutionContext { ParentContext = parent };

            Assert.AreSame<object?>(parent, context.ParentContextLatest);
        }

        [TestMethod]
        public void FakePluginExecutionContext_Clone_Should_CopyV7ValuesIndependently()
        {
            var parent = new FakePluginExecutionContext();
            var context = new FakePluginExecutionContext
            {
                ParentContext = parent,
                TenantId = Guid.NewGuid(),
                AuthenticatedUserId = Guid.NewGuid(),
                PreEntityImagesCollection = [new EntityImageCollection { { "a", new Entity("account") } }]
            };

            var clone = context.Clone();

            Assert.AreEqual(context.TenantId, clone.TenantId);
            Assert.AreEqual(context.AuthenticatedUserId, clone.AuthenticatedUserId);
            Assert.AreNotSame(context.PreEntityImagesCollection, clone.PreEntityImagesCollection);
            Assert.AreNotSame(context.PreEntityImagesCollection[0], clone.PreEntityImagesCollection[0]);
            Assert.AreEqual(1, clone.PreEntityImagesCollection[0].Count);
            Assert.AreSame<object?>(parent, context.ParentContext, "Cloning should not alter the source's ParentContext.");
            Assert.AreNotSame<object?>(parent, clone.ParentContext, "The clone should have a cloned ParentContext.");
        }

        private class NonV7PluginExecutionContext : IPluginExecutionContext
        {
            public int Stage { get; set; }
            public IPluginExecutionContext? ParentContext { get; set; }
            public int Mode { get; set; }
            public int IsolationMode { get; set; }
            public int Depth { get; set; }
            public string MessageName { get; set; } = string.Empty;
            public string PrimaryEntityName { get; set; } = string.Empty;
            public Guid? RequestId { get; set; }
            public string SecondaryEntityName { get; set; } = string.Empty;
            public ParameterCollection InputParameters { get; set; } = new();
            public ParameterCollection OutputParameters { get; set; } = new();
            public ParameterCollection SharedVariables { get; set; } = new();
            public Guid UserId { get; set; }
            public Guid InitiatingUserId { get; set; }
            public Guid BusinessUnitId { get; set; }
            public Guid OrganizationId { get; set; }
            public string OrganizationName { get; set; } = string.Empty;
            public Guid PrimaryEntityId { get; set; }
            public EntityImageCollection PreEntityImages { get; set; } = new();
            public EntityImageCollection PostEntityImages { get; set; } = new();
            public EntityReference OwningExtension { get; set; } = new();
            public Guid CorrelationId { get; set; }
            public bool IsExecutingOffline { get; set; }
            public bool IsOfflinePlayback { get; set; }
            public bool IsInTransaction { get; set; }
            public Guid OperationId { get; set; }
            public DateTime OperationCreatedOn { get; set; }
        }
    }
}
