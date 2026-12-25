using System.Collections.Generic;
using NUnit.Framework;
using QuestApp.Modules;

namespace QuestApp.Tests
{
    public sealed class AppModuleCatalogTests
    {
        [Test]
        public void All_ContainsExpectedUniqueModuleDefinitions()
        {
            IReadOnlyList<AppModuleDefinition> modules = AppModuleCatalog.All;
            var ids = new HashSet<AppModuleId>();

            Assert.That(modules, Is.Not.Null);
            Assert.That(modules.Count, Is.EqualTo(4));

            for (int i = 0; i < modules.Count; i++)
            {
                AppModuleDefinition module = modules[i];

                Assert.That(module, Is.Not.Null);
                Assert.That(string.IsNullOrWhiteSpace(module.Title), Is.False);
                Assert.That(string.IsNullOrWhiteSpace(module.Status), Is.False);
                Assert.That(string.IsNullOrWhiteSpace(module.Description), Is.False);
                Assert.That(ids.Add(module.Id), Is.True, "Module IDs must be unique.");
            }
        }

        [TestCase(AppModuleId.Media, "MÍDIA")]
        [TestCase(AppModuleId.Device, "DISPOSITIVO")]
        [TestCase(AppModuleId.Information, "INFORMAÇÕES")]
        [TestCase(AppModuleId.Integrations, "INTEGRAÇÕES")]
        public void Find_ReturnsModuleById(AppModuleId id, string expectedTitle)
        {
            AppModuleDefinition module = AppModuleCatalog.Find(id);

            Assert.That(module, Is.Not.Null);
            Assert.That(module.Title, Is.EqualTo(expectedTitle));
        }

        [Test]
        public void Find_UnknownId_ReturnsNull()
        {
            AppModuleDefinition module = AppModuleCatalog.Find((AppModuleId)999);

            Assert.That(module, Is.Null);
        }
    }
}
