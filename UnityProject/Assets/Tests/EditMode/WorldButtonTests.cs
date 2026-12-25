using NUnit.Framework;
using QuestApp.UI;
using UnityEngine;

namespace QuestApp.Tests
{
    public sealed class WorldButtonTests
    {
        [Test]
        public void Press_InvokesRegisteredAction()
        {
            GameObject buttonObject = new GameObject("Test World Button");

            try
            {
                WorldButton button = buttonObject.AddComponent<WorldButton>();
                bool pressed = false;

                button.Initialize(null, null, () => pressed = true);
                button.Press();

                Assert.That(pressed, Is.True);
            }
            finally
            {
                Object.DestroyImmediate(buttonObject);
            }
        }

        [Test]
        public void Hover_RemainsActiveUntilAllPointersLeave()
        {
            GameObject buttonObject = new GameObject("Test World Button");

            try
            {
                WorldButton button = buttonObject.AddComponent<WorldButton>();
                button.Initialize(null, null, null);

                button.SetPointerHover(0, true);
                button.SetPointerHover(1, true);
                button.SetPointerHover(0, false);

                Assert.That(button.IsHovered, Is.True);

                button.SetPointerHover(1, false);

                Assert.That(button.IsHovered, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(buttonObject);
            }
        }
    }
}
