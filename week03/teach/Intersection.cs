public static class Intersection {
    public static void Run() {
        var A = new HashSet<int> { 1, 2, 3, 4 };
        var B = new HashSet<int> { 3, 4, 5, 6 };
        
        var result = FindIntersection(A, B);
        Console.WriteLine($"Intersection: [{string.Join(", ", result)}]"); 
        // Expect {3, 4} because these are the items in both sets

        var C = new HashSet<int> { 1, 2, 3, 4 };
        var D = new HashSet<int> { 5, 6, 7 };
      
        var result2 = FindIntersection(C, D);
        Console.WriteLine($"Intersection: [{string.Join(", ", result2)}]"); 
        // Expect {} because there are no common items between the sets

        var E = new HashSet<int> { 1, 2, 3 };
        var F = new HashSet<int> { };
        var result3 = FindIntersection(E, F);
        Console.WriteLine($"Intersection: [{string.Join(", ", result3)}]"); 
        // Expect {} because F is empty, so there are no common items
    }


    private static HashSet<int> FindIntersection(HashSet<int> a, HashSet<int> b) {
       
        // O(min(n, m))

        var result = new HashSet<int>();
        HashSet<int> smallest, largest;   

        smallest = a.Count < b.Count ? a : b;
        largest = a.Count < b.Count ? b : a;

        foreach (var item in smallest) {
            if (largest.Contains(item)) { // O(1) for HashSet
                result.Add(item);
            }   
        } 

        return result;
    }
     
}