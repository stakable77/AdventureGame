namespace AdventureGame;

public class Room
{
	public const string NORTH = "NORTH";
	public const string SOUTH = "SOUTH";
	public const string EAST = "EAST";
	public const string WEST = "WEST";


	public string Name { get; }
	public string Description { get; set; }

	public Room? North { get; set; }
	public Room? South { get; set; }
	public Room? East { get; set; }
	public Room? West { get; set; }

	public Room(string name, string description)
	{
		Name = name;
		Description = description;
	}
}