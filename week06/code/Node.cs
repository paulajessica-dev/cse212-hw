public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    public void Insert(int value)
    {
        // TODO Start Problem 1

        if (value == Data)
            return; // Value already exists, do not insert duplicates

        if (value < Data)
        {
            // Insert to the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else
        {
            // Insert to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    public bool Contains(int value)
    {
        // TODO Start Problem 2
        if (value == Data) // Found the value
            return true;
        else if (value < Data)
            return Left?.Contains(value) ?? false; // If Left is null, return false; otherwise, call Contains on Left
        else
            return Right?.Contains(value) ?? false; // If Right is null, return false; otherwise, call Contains on Right
    }

    public int GetHeight()
    {
        // TODO Start Problem 4
        if (this == null)
            return -1; // Base case: if the node is null, height is -1

        int leftHeight = Left?.GetHeight() ?? 0; // If Left is null, height is 0; otherwise, call GetHeight on Left
        int rightHeight = Right?.GetHeight() ?? 0; // If Right is null, height is 0; otherwise, call GetHeight on Right
        return Math.Max(leftHeight, rightHeight) + 1;
    }
}