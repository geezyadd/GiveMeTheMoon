using System;
using System.Linq;
using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using Features.HintModule.Contracts;
using NUnit.Framework;

namespace Features.DiveTutorialModule.Editor.Tests {
    public sealed class DiveTutorialConfigurationGuardTests {
        [Test]
        public void EveryStepHasOneDefinitionWithHints() {
            DiveTutorialConfiguration configuration = AddressableConfigurationLoader.Load<DiveTutorialConfiguration>(
                Address.Configurations.DiveTutorialConfiguration_Default);

            foreach (DiveTutorialStep step in Enum.GetValues(typeof(DiveTutorialStep)).Cast<DiveTutorialStep>()) {
                if (step == DiveTutorialStep.None)
                    continue;

                DiveTutorialStepDefinition definition = configuration.Steps.Single(item => item.Step == step);
                CollectionAssert.IsNotEmpty(definition.Hints);
                CollectionAssert.DoesNotContain(definition.Hints, HintType.None);
            }
        }
    }
}
