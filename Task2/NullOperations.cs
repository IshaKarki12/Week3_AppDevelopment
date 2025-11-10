
class NullOperations
{
    public void PerformNullChecks()
    {
        // Declaring a string variable and assign null
        string username = null;

        // Ternary Operator check
        Console.WriteLine(username == null ? "Username is not available" : username);

        // Null-Coalescing Operator (??)
        Console.WriteLine(username ?? "Username is not available (using ?? operator)");

        //Null-Coalescing Assignment Operator (??=)
        username ??= "DefaultUser";
        Console.WriteLine("Updated Username: " + username);
    }
}