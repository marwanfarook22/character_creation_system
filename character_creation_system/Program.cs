new Appliction(new UserCommunication()).MainProgram();
public class Appliction
{
    private IUserCommunication _userCommunication;

    public Appliction(UserCommunication communication)
    {
        _userCommunication = communication;
    }

    public void MainProgram()
    {
        _userCommunication.userInterface();
        Console.ReadKey();
    }

}










