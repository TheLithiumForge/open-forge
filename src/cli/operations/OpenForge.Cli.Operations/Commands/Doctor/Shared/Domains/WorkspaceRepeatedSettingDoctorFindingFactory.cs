using OpenForge.Cli.Core.Commands.Doctor.Models.Result;
using OpenForge.Cli.Core.Framework.Settings;

namespace OpenForge.Cli.Core.Commands.Doctor.Shared.Domains;

internal static class WorkspaceRepeatedSettingDoctorFindingFactory
{
    internal static DoctorFinding Create(string name)
        => DoctorDomainSupport.Create(
            DoctorDomainSupport.Warning(DoctorFindingKind.WorkspaceSettingRepeated, WorkspaceSettingsDefinitions.RepeatedCause(name), DoctorResolutionLane.ManualDecision),
            DoctorDomainSupport.Subject(DoctorSubjectKind.Path, WorkspaceSettingsDefinitions.RelativePath, name),
            DoctorDomainSupport.Provenance(DoctorDomainKind.WorkspaceEntry, DoctorProvenanceSource.WorkspaceEntry, WorkspaceSettingsDefinitions.RelativePath),
            [new DoctorAuthoredValueEvidence(name, Location: null)]);
}
