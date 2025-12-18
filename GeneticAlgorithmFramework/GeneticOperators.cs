using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneticAlgorithmFramework
{
    public interface ISelectionStrategy
    {
        IEnumerable<IChromosome> SelectParents(List<IChromosome> population);
    }

    public interface IMutationStrategy
    {
        void Mutate(IChromosome chromosome);
    }

    public interface ICrossoverStrategy
    {
        IChromosome Crossover(IChromosome parent1, IChromosome parent2);
    }
}
