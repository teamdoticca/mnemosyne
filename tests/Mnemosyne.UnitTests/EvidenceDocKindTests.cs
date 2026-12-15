using FluentAssertions;
using Mnemosyne;

namespace Mnemosyne.UnitTests;

public class EvidenceDocKindTests
{
    [Fact]
    public void Nested_evidence_readme_is_index_not_epic()
    {
        var conventions = MarkdownConventionsOptions.CreateDefault();
        conventions = new MarkdownConventionsOptions
        {
            EpicRoots = conventions.EpicRoots,
            ArchiveRoots = conventions.ArchiveRoots,
            DocsHostFolders = conventions.DocsHostFolders,
            PlanningHostFolders = conventions.PlanningHostFolders,
            RoadmapFileNames = conventions.RoadmapFileNames,
            ExecutionPlanFileNames = conventions.ExecutionPlanFileNames,
            StrategyFileNames = conventions.StrategyFileNames,
            ProgramIndexPaths = conventions.ProgramIndexPaths,
            PathTagRules = conventions.PathTagRules,
            PathDocKindRules =
            [
                new PathDocKindRule("documentation/**/epics/**/README.md", "Epic"),
                new PathDocKindRule("documentation/**/README.md", "Index"),
            ],
            StatusTableColumns = conventions.StatusTableColumns,
            StatusTokenAliases = conventions.StatusTokenAliases,
            KeySectionNames = conventions.KeySectionNames,
            GuidancePins = conventions.GuidancePins,
            ShowActiveEpicsInGuidance = conventions.ShowActiveEpicsInGuidance,
            ShowDoneInGuidance = conventions.ShowDoneInGuidance,
            PinExcludeGlobs = conventions.PinExcludeGlobs,
            NestedProgramPins = conventions.NestedProgramPins,
        };

        var doc = MnemosyneFacade.Parse(
            "# Evidence index\n",
            new MarkdownParseOptions
            {
                Path = "documentation/api/delivery/roadmap/epics/08-pilot-evidence/evidence/README.md",
                Conventions = conventions,
            });

        doc.Semantics.DocKind.Should().Be(DocumentKind.Index);
    }
}
