public class UserCommunication : IUserCommunication
{
    private string[] mainCharchters = ["Warrior", "Mage", "Archaer"];
    public void userInterface()
    {
        message("\n=== Choose Your Main Character ===\n");

        for (int i = 0; i < mainCharchters.Length; i++)
        {
            message($"  [{i}] {mainCharchters[i]}");
        }
        message("\n==================================");
        Console.Write("Enter your choice (0-2): ");
        userinteraction();
    }
    public void userinteraction()
    {
        bool validInput = false;

        while (!validInput)  // Loop while input is NOT valid
        {
            string userInput = Console.ReadLine();

            switch (userInput)
            {
                case "0":
                    new WarriorCharachter().DisplayCharacterInfo();
                    validInput = true;  // Exit loop after valid input
                    break;
                case "1":
                    new MageCharachter().DisplayCharacterInfo();
                    validInput = true;
                    break;
                case "2":
                    new ArcherCharachter().DisplayCharacterInfo();
                    validInput = true;
                    break;
                default:
                    message("Invalid input. Please enter 0, 1, or 2.");
                    break;
            }
        }
    }


    private void message(string Messgae)
    {
        Console.WriteLine(Messgae);
    }

}










