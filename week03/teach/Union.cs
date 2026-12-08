
 public static class Union {
    public static void Run() {

        var A = new HashSet<int> { 1, 2, 3, 4 };
        var B = new HashSet<int> { 3, 4, 5, 6 };
        
        var result = FindUnion(A, B);
        Console.WriteLine($"Union: [{string.Join(", ", result)}]"); 
        // Expect {1,2,3,4,5,6} because these are all the unique items in either set

        var C = new HashSet<int> { 1, 2, 3, 4 };
        var D = new HashSet<int> { 5, 6, 7 };
      
        var result2 = FindUnion(C, D);
        Console.WriteLine($"Union: [{string.Join(", ", result2)}]"); 
        // Expect {1,2,3,4,5,6,7} because these are all the unique items in either set

        var E = new HashSet<int> { 1, 2, 3 };
        var F = new HashSet<int> { };
        var result3 = FindUnion(E, F);
        Console.WriteLine($"Union: [{string.Join(", ", result3)}]"); 
        // Expect {1,2,3} because these are all the unique items in either set (F is empty)
    }


    private static HashSet<int> FindUnion(HashSet<int> a, HashSet<int> b) {
        // O(n + m)

        var result = new HashSet<int>();

        foreach (var item in a) {
            result.Add(item);
        }
        foreach (var item in b) {
            result.Add(item);
        }

        return result;

    }
}