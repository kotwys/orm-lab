namespace Common.Commands;

public record CommandDefinition(string Name, string Description, Action Execute);

public interface IFeatureCommandProvider
{
    IEnumerable<CommandDefinition> GetCommands();
}
