using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneticAlgorithmFramework
{
    public class TournamentSelection : ISelectionStrategy
    {
        private readonly Random _random = new();

        public IEnumerable<IChromosome> SelectParents(List<IChromosome> population)
        {
            return Enumerable.Range(0, 2)
                .Select(_ => population
                    .OrderBy(_ => _random.Next())
                    .Take(5)
                    .OrderByDescending(c => c.Fitness)
                    .First());
        }
    }

    public class DefaultMutation : IMutationStrategy
    {
        public void Mutate(IChromosome chromosome) => chromosome.Mutate();
    }

    public class DefaultCrossover : ICrossoverStrategy
    {
        public IChromosome Crossover(IChromosome p1, IChromosome p2) => p1.Crossover(p2);
    }
}
