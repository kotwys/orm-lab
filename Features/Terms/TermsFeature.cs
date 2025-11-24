using Common;
using Common.Commands;
using Common.Entities;

namespace Features.Terms;

public class TermsFeature : IFeatureCommandProvider
{
    private readonly MarkSheetContext _context;

    public TermsFeature(MarkSheetContext context)
    {
        _context = context;
    }

    public IEnumerable<CommandDefinition> GetCommands()
    {
        yield return new CommandDefinition(
            Name: "terms",
            Description: "показать список семестров",
            Execute: PrintTerms
        );
    }

    private void PrintTerms()
    {
        foreach (var term in _context.Terms)
        {
            Console.WriteLine($"  {term.Name} ({term.StartDate:dd.MM.yyyy}–{term.EndDate:dd.MM.yyyy})");
        }
    }
}
