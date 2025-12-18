namespace GeneticAlgorithmFramework
{
    /// <summary>
    /// This represents an individual in the population. It is problem-specific, so users of the framework will implement their own chromosome logic.
    /// </summary>
    public interface IChromosome
    {
        double Fitness { get; }
        void EvaluateFitness();
        IChromosome Crossover(IChromosome partner);
        void Mutate();
        IChromosome Clone();
    }
}
