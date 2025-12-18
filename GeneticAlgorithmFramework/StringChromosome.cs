namespace GeneticAlgorithmFramework
{
    public class StringChromosome : IChromosome
    {
        private static readonly Random _random = new();
        private const string Target = "HELLO WORLD";
        private const string Charset = "ABCDEFGHIJKLMNOPQRSTUVWXYZ ";
        public string Genes { get; private set; }
        public double Fitness { get; private set; }

        private StringChromosome(string genes)
        {
            Genes = genes;
            EvaluateFitness();
        }

        public static StringChromosome CreateRandom()
        {
            var genes = new string(Enumerable.Range(0, Target.Length)
                .Select(_ => Charset[_random.Next(Charset.Length)]).ToArray());
            return new StringChromosome(genes);
        }
        public void EvaluateFitness()
        {
            int score = 0;
            for (int i = 0; i < Target.Length; i++)
                if (Genes[i] == Target[i]) score++;
            Fitness = score;
        }
        public IChromosome Crossover(IChromosome partner)
        {
            var p2 = (StringChromosome)partner;
            char[] childGenes = new char[Genes.Length];
            for (int i = 0; i < Genes.Length; i++)
            {
                childGenes[i] = _random.NextDouble() < 0.5 ? Genes[i] : p2.Genes[i];
            }
            return new StringChromosome(new string(childGenes));
        }
        public void Mutate()
        {
            char[] chars = Genes.ToCharArray();
            int index = _random.Next(chars.Length);
            chars[index] = Charset[_random.Next(Charset.Length)];
            Genes = new string(chars);
            EvaluateFitness();
        }
        public IChromosome Clone()
        {
            return new StringChromosome(Genes);
        }
    }
}
