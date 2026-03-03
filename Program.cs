using System;
using System.Collections.Generic;

namespace MovieCollection
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Queue<string> movieQueue = new Queue<string>();
            movieQueue.Enqueue("The Matrix");
            movieQueue.Enqueue("Inception");
            movieQueue.Enqueue("Interstellar");
            movieQueue.Enqueue("Avatar");
            movieQueue.Enqueue("The Godfather");

            if (movieQueue.Contains("Inception"))
                Console.WriteLine("Queue contains Inception.");

            string removedMovie = movieQueue.Dequeue();
            Console.WriteLine($"Removed from queue: {removedMovie}");

            Console.WriteLine($"Queue count: {movieQueue.Count}");
            Console.WriteLine("Queue contents:");
            foreach (var movie in movieQueue)
                Console.WriteLine(movie);

            Console.WriteLine("\n==========================\n");

            Stack<string> movieStack = new Stack<string>();
            movieStack.Push("Titanic");
            movieStack.Push("Jurassic Park");
            movieStack.Push("The Dark Knight");
            movieStack.Push("Pulp Fiction");
            movieStack.Push("Forrest Gump");

            if (movieStack.Contains("Pulp Fiction"))
                Console.WriteLine("Stack contains Pulp Fiction.");

            string poppedMovie = movieStack.Pop();
            Console.WriteLine($"Removed from stack: {poppedMovie}");

            Console.WriteLine($"Stack count: {movieStack.Count}");
            Console.WriteLine("Stack contents:");
            foreach (var movie in movieStack)
                Console.WriteLine(movie);

            Console.WriteLine("\n==========================\n");

            LinkedList<string> movieLinkedList = new LinkedList<string>();
            movieLinkedList.AddLast("Star Wars");
            movieLinkedList.AddLast("The Lord of the Rings");
            movieLinkedList.AddLast("The Avengers");
            movieLinkedList.AddLast("Frozen");
            movieLinkedList.AddLast("Toy Story");

            Console.WriteLine($"First movie in linked list: {movieLinkedList.First.Value}");
            Console.WriteLine($"Last movie in linked list: {movieLinkedList.Last.Value}");

            var middleNode = movieLinkedList.First.Next.Next;
            movieLinkedList.AddAfter(middleNode, "Gladiator");

            movieLinkedList.Remove("Frozen");

            Console.WriteLine($"LinkedList count: {movieLinkedList.Count}");
            Console.WriteLine("LinkedList contents:");
            foreach (var movie in movieLinkedList)
                Console.WriteLine(movie);

            Console.WriteLine("\n==========================\n");

            Dictionary<int, string> movieDictionary = new Dictionary<int, string>();
            movieDictionary.Add(1, "The Shawshank Redemption");
            movieDictionary.Add(2, "Fight Club");
            movieDictionary.Add(3, "The Lion King");
            movieDictionary.Add(4, "The Prestige");
            movieDictionary.Add(5, "Coco");

            Console.WriteLine("Dictionary Keys:");
            foreach (var key in movieDictionary.Keys)
                Console.WriteLine(key);

            Console.WriteLine("\nDictionary Values:");
            foreach (var value in movieDictionary.Values)
                Console.WriteLine(value);

            Console.WriteLine("\nDictionary Key/Value pairs:");
            foreach (var kvp in movieDictionary)
                Console.WriteLine($"{kvp.Key} => {kvp.Value}");

            movieDictionary.Remove(3);

            Console.WriteLine($"\nDictionary count after removal: {movieDictionary.Count}");

            Console.WriteLine("\n==========================\n");

            HashSet<string> hashSet1 = new HashSet<string>() { "Inception", "Avatar", "Titanic", "Pulp Fiction", "Gladiator" };
            HashSet<string> hashSet2 = new HashSet<string>() { "The Matrix", "Interstellar", "Gladiator", "Avatar", "Forrest Gump" };
            HashSet<string> hashSet3 = new HashSet<string>() { "Coco", "Frozen", "Inception", "The Lion King", "Fight Club" };

            hashSet1.UnionWith(hashSet2);

            hashSet1.UnionWith(hashSet3);

            Console.WriteLine("Combined HashSet contents:");
            foreach (var movie in hashSet1)
                Console.WriteLine(movie);

            Console.WriteLine("\n==========================\n");
        }
    }
}
