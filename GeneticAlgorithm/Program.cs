using GeneticAlgorithmFramework;

//Reference -> https://www.woodruff.dev/day-28-building-a-pluggable-genetic-algorithms-framework-in-c/

var ga = new GeneticAlgorithmEngine(
    chromosomeFactory: StringChromosome.CreateRandom,
    selection: new TournamentSelection(),
    crossover: new DefaultCrossover(),
    mutation: new DefaultMutation(),
    populationSize: 100,
    generations: 50);
ga.Run();