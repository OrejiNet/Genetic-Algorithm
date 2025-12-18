using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneticAlgorithmFramework
{
    public class GeneticAlgorithmEngine(
        Func<IChromosome> chromosomeFactory,
        ISelectionStrategy selection,
        ICrossoverStrategy crossover,
        IMutationStrategy mutation,
        int populationSize,
        int generations)
    {
        private List<IChromosome> _population =
            Enumerable.Range(0,populationSize).
            Select(_=> chromosomeFactory()).ToList();

        public void Run()
        {
            for (int gen = 0; gen < generations; gen++)
            {
                foreach (var individual in _population)
                    individual.EvaluateFitness();
                _population = _population.OrderByDescending(c => c.Fitness).ToList();
                Console.WriteLine($"Gen {gen}: Best = {_population.First().Fitness}");
                var newPopulation = new List<IChromosome>();
                while (newPopulation.Count < populationSize)
                {
                    var parents = selection.SelectParents(_population).ToList();
                    var child = crossover.Crossover(parents[0], parents[1]);
                    mutation.Mutate(child);
                    newPopulation.Add(child);
                }
                _population = newPopulation;
            }
        }
    }
}
