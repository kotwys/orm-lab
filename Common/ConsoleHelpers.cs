using Microsoft.EntityFrameworkCore;

namespace Common;

public class InputEndedException : Exception
{
    public InputEndedException() : base("EOS") { }
}

public static class ConsoleHelpers
{
    public static Func<string, (bool, TEntity?)> EntityFinder<TEntity>(
        DbSet<TEntity> table,
        string notFoundMessage
    ) where TEntity : class
    {
        return input =>
        {
            if (int.TryParse(input, out var id))
            {
                var entity = table.Find(id);
                if (entity != null)
                {
                    return (true, entity);
                }
                else
                {
                    Console.WriteLine(notFoundMessage);
                    return (false, default);
                }
            }
            else
            {
                return (false, default);
            }
        };
    }

    public static T Ask<T>(
        string prompt,
        Func<string, (bool, T?)> retriever,
        Action? help = null
    )
    {
        for (;;)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (input == null)
                throw new InputEndedException();

            input = input.Trim();
            if (help != null && input == "?")
            {
                help();
                continue;
            }

            var (ok, result) = retriever(input);
            if (ok)
                return result!;
        }
    }
}
