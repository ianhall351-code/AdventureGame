namespace AdventureGame;

public class AdventureGame
{
	public readonly string GO_NORTH = "W";
	public readonly string GO_SOUTH = "S";
	public readonly string GO_EAST = "D";
	public readonly string GO_WEST = "A";
	public readonly string GET_LAMP = "L";
	public readonly string GET_KEY = "K";
	public readonly string OPEN_CHEST = "O";
	public readonly string GO_EXIT = "E";
	public readonly string QUIT = "Q";

	private Adventurer adventurer;
	private Room[,] dungeon;
	private int aRow;
	private int aCol;
	private int grueRow;
	private int grueCol;
	private bool isChestOpen;
	private bool hasPlayerQuit;
	private bool isAdventureAlive;
	private bool hasReachedExit;
	private string lastDirection;
	private int grueTurnCounter;

	public AdventureGame()
	{

	}

	public void Start()
	{
		Init();

		ShowGameStartScreen();

		string input;

		do
		{
			ShowScene();

			do
			{
				ShowInputOptions();

				input = GetInput();
			}
			while(!IsValidInput(input));

			ProcessInput(input);

			UpdateGameState();
		}
		while(!IsGameOver());

		ShowGameOverScreen();
	}
	private void LoadDungeon(string filePath)
	{
		string[] lines = File.ReadAllLines(filePath);
		int rows = 0, cols = 0;
		int exitRow = 0, exitCol = 0;
		int lampRow = 0, lampCol = 0;
		int keyRow = 0, keyCol = 0;
		int chestRow = 0, chestCol = 0;

		foreach(string line in lines)
		{
			string[] parts = line.Split(' ');
			if(parts[0] == "ROWS") rows = int.Parse(parts[1]);
			else if(parts[0] == "COLS") cols = int.Parse(parts[1]);
			else if(parts[0] == "ADVENTURER") { aRow = int.Parse(parts[1]); aCol = int.Parse(parts[2]); }
			else if(parts[0] == "GRUE") { grueRow = int.Parse(parts[1]); grueCol = int.Parse(parts[2]); }
			else if(parts[0] == "EXIT") { exitRow = int.Parse(parts[1]); exitCol = int.Parse(parts[2]); }
			else if(parts[0] == "LAMP") { lampRow = int.Parse(parts[1]); lampCol = int.Parse(parts[2]); }
			else if(parts[0] == "KEY") { keyRow = int.Parse(parts[1]); keyCol = int.Parse(parts[2]); }
			else if(parts[0] == "CHEST") { chestRow = int.Parse(parts[1]); chestCol = int.Parse(parts[2]); }
		}

		dungeon = new Room[rows, cols];
		int roomIndex = 0;
		bool readingRooms = false;

		foreach(string line in lines)
		{
			if(line == "ROOMS") { readingRooms = true; continue; }
			if(!readingRooms) continue;

			string[] parts = line.Split(' ');
			Room r = new Room();
			r.SetLit(parts[0] == "1");
			r.SetNorth(parts[1] == "1");
			r.SetSouth(parts[2] == "1");
			r.SetEast(parts[3] == "1");
			r.SetWest(parts[4] == "1");
			r.SetDescription(parts[5]);

			int row = roomIndex / cols;
			int col = roomIndex % cols;
			dungeon[row, col] = r;
			roomIndex++;
		}

		dungeon[exitRow, exitCol].SetExit(true);
		dungeon[lampRow, lampCol].SetLamp(true);
		dungeon[keyRow, keyCol].SetKey(true);
		dungeon[chestRow, chestCol].SetChest(true);
	}
	private void Init()
	{
		adventurer = new Adventurer();

		isChestOpen = false;
		hasPlayerQuit = false;
		isAdventureAlive = true;
		hasReachedExit = false;
		grueTurnCounter = 0;

		lastDirection = string.Empty;

		LoadDungeon("dungeon1.txt");
	}

	private void ShowGameStartScreen()
	{
		Console.WriteLine("Welcome to Adventure Game!");
	}

	private void ShowScene()
	{
		var r = dungeon[aRow, aCol];

		if(adventurer.HasLamp() || r.IsLit())
		{
			Console.WriteLine(r.GetDescription());
		}
		else
		{
			Console.WriteLine("This room is pitch black!");
		}
	}

	private void ShowInputOptions()
	{
		string options = ""
		+ $"GO NORTH [{GO_NORTH}] | GO EAST [{GO_EAST}] | GET LAMP [{GET_LAMP}] | OPEN CHEST [{OPEN_CHEST}]\n"
		+ $"GO SOUTH [{GO_SOUTH}] | GO WEST [{GO_WEST}] | GET KEY  [{GET_KEY}] | GO EXIT    [{GO_EXIT}] | QUIT [{QUIT}]\n"
		+ $"> ";

		Console.Write(options);
	}

	private string GetInput()
	{
		return Console.ReadLine()!.ToUpper();
	}

	private bool IsValidInput(string input)
	{
		string[] validInputs = { GO_NORTH, GO_SOUTH, GO_EAST, GO_WEST, GET_LAMP, GET_KEY, OPEN_CHEST, GO_EXIT, QUIT };

		if(!validInputs.Contains(input))
		{
			Console.WriteLine("ERROR: Invalid input. Please try again.");
			return false;
		}

		return true;
	}

	private void ProcessInput(string input)
	{
		Room r = dungeon[aRow, aCol];

		if(!adventurer.HasLamp() && !r.IsLit() && input != lastDirection)
		{
			Console.WriteLine("You got eaten alive by the Grue!");
			isAdventureAlive = false;
		}
		else if(input == GO_NORTH)
		{
			GoNorth(r);
		}
		else if(input == GO_SOUTH)
		{
			GoSouth(r);
		}
		else if(input == GO_EAST)
		{
			GoEast(r);
		}
		else if(input == GO_WEST)
		{
			GoWest(r);
		}
		else if(input == GET_LAMP)
		{
			GetLamp(r);
		}
		else if(input == GET_KEY)
		{
			GetKey(r);
		}
		else if(input == OPEN_CHEST)
		{
    		OpenChest(r);
		}
		else if(input == GO_EXIT)
		{
    		GoExit(r);
		}
		else// if(input == QUIT)
		{
			Quit();
		}
	}
	private void UpdateGameState()
	{
		if(isChestOpen)
		{
			grueTurnCounter++;
			if(grueTurnCounter % 3 == 0)
			{
				MoveGrue();
			}
		}

		if(grueRow == aRow && grueCol == aCol && isChestOpen)
		{
			Console.WriteLine("The Grue found you and ate you alive!");
			isAdventureAlive = false;
		}
	}
	private void MoveGrue()
	{
    	if(grueRow < aRow) grueRow++;
    	else if(grueRow > aRow) grueRow--;

    	if(grueCol < aCol) grueCol++;
    	else if(grueCol > aCol) grueCol--;
	}

	private bool IsGameOver()
	{
    	return hasReachedExit || hasPlayerQuit || !isAdventureAlive;
	}	

	private void ShowGameOverScreen()
	{
		Console.WriteLine("Game Over!");
	}

	private void GoNorth(Room r)
	{
		if(r.HasNorth())
		{
			aRow -= 1;
			lastDirection = GO_SOUTH;
		}
		else
		{
			Console.WriteLine("You cannot go north!\a");
		}
	}

	private void GoSouth(Room r)
	{
		if(r.HasSouth())
		{
			aRow += 1;
			lastDirection = GO_NORTH;
		}
		else
		{
			Console.WriteLine("You cannot go south!\a");
		}
	}

	private void GoEast(Room r)
	{
		if(r.HasEast())
		{
			aCol += 1;
			lastDirection = GO_WEST;
		}
		else
		{
			Console.WriteLine("You cannot go east!\a");
		}
	}

	private void GoWest(Room r)
	{
		if(r.HasWest())
		{
			aCol -= 1;
			lastDirection = GO_EAST;
		}
		else
		{
			Console.WriteLine("You cannot go west!\a");
		}
	}

	private void GetLamp(Room r)
	{
		if(r.HasLamp())
		{
			Console.WriteLine("You got the lamp!");
			adventurer.SetLamp(true);
			r.SetLamp(false);
		}
		else
		{
			Console.WriteLine("There is no lamp in this room.");
		}
	}

	private void GetKey(Room r)
	{
		if(r.HasKey())
		{
			Console.WriteLine("You got the key!");
			adventurer.SetKey(true);
			r.SetKey(false);
		}
		else
		{
			Console.WriteLine("There is no key in this room.");
		}
	}

	private void OpenChest(Room r)
	{
		if(r.HasChest())
		{
			if(adventurer.HasKey())
			{
				Console.WriteLine("You got the treasure!");
				isChestOpen = true;
			}
			else
			{
				Console.WriteLine("You do not have the key!");
			}
		}
		else
		{
			Console.WriteLine("There is no chest in this room.");
		}
	}

	private void GoExit(Room r)
	{
    	if(r.HasExit())
		{
        	if(isChestOpen)
        	{
            Console.WriteLine("You escaped the dungeon! You win!");
            hasReachedExit = true;
        	}
        	else
        	{
            	Console.WriteLine("You need to find the treasure first!");
        	}
   		}
		else
    	{
        	Console.WriteLine("There is no exit in this room.");
    	}
	}

	private void Quit()
	{
		Console.WriteLine("You quit the game!");
		hasPlayerQuit = true;
	}
}
