using System.CommandLine;
using OpenForge.Cli.Core.Shell.Definitions.Models;

namespace OpenForge.Cli.Core.Commands.Context.Models.Binding;

internal sealed record ContextSymbols(
    Command ContextCommand,
    Argument<string[]> Sources,
    Option<bool> AdditionsOnly,
    Option<string[]> Content,
    Option<string[]> FollowLinks,
    Option<string[]> For,
    Option<string[]> OnDemandMatches)
{
    internal static ContextSymbols Create()
    {
        var command = new Command(
            ContextDefinitions.ContextCommand.Name,
            ContextDefinitions.ContextCommand.Description);
        var sources = new Argument<string[]>(ContextDefinitions.SourcesName)
        {
            Description = ContextDefinitions.SourcesDescription,
            Arity = ArgumentArity.ZeroOrMore,
        };
        var additionsOnly = new Option<bool>(ContextDefinitions.AdditionsOnly.Name)
        {
            Description = ContextDefinitions.AdditionsOnly.Description,
            Arity = ArgumentArity.Zero,
        };
        var content = CreateScalar(ContextDefinitions.Content);
        var followLinks = CreateScalar(ContextDefinitions.FollowLinks);
        var forPaths = CreateRepeatable(ContextDefinitions.For);
        var onDemandMatches = CreateScalar(ContextDefinitions.OnDemandMatches);

        command.Arguments.Add(sources);
        command.Options.Add(additionsOnly);
        command.Options.Add(content);
        command.Options.Add(followLinks);
        command.Options.Add(forPaths);
        command.Options.Add(onDemandMatches);
        return new ContextSymbols(
            ContextCommand: command,
            Sources: sources,
            AdditionsOnly: additionsOnly,
            Content: content,
            FollowLinks: followLinks,
            For: forPaths,
            OnDemandMatches: onDemandMatches);
    }

    private static Option<string[]> CreateScalar(
        CliOptionDefinition<string[]> definition)
        => new(definition.Name)
        {
            Description = definition.Description,
            HelpName = definition.ValueName,
            Arity = ArgumentArity.ZeroOrMore,
            AllowMultipleArgumentsPerToken = false,
        };

    private static Option<string[]> CreateRepeatable(
        CliOptionDefinition<string[]> definition)
        => new(definition.Name)
        {
            Description = definition.Description,
            HelpName = definition.ValueName,
            Arity = ArgumentArity.ZeroOrMore,
            AllowMultipleArgumentsPerToken = false,
        };
}
