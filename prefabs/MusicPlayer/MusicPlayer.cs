using System.Collections.Generic;
using System.Linq;

public partial class MusicPlayer : Node
{
	[Export]
	private string SourceFolder = "./custom/music";

	[Export]
	private bool IncludeSharedFiles = true;

	[Export]
	private bool LoopMusic = true;


	private AudioStreamPlayer2D Music;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		try
		{
			GGLogger.DebugLogToFile($"Readying {nameof(MusicPlayer)} prefab...");
			Music = (AudioStreamPlayer2D)GetNode(nameof(Music));
			if(false == LoopMusic)
			{
				Music.Finished += LoadMusic;
			}
			LoadMusic();
			GGLogger.DebugLogToFile($"Successfully readied {nameof(MusicPlayer)} prefab.");
        }
        catch (Exception error)
        {
            GGLogger.LogException($"Error occurred while readying {nameof(MusicPlayer)} prefab", error);
        }
    }


	private void LoadMusic()
	{
		if (false == Directory.Exists("./custom")
			|| false == Directory.Exists("./custom/music"))
		{
            Directory.CreateDirectory("./custom/music");
		}

		string audioFile = GetRandomMusicFile();
		if (string.IsNullOrEmpty(audioFile))
		{
			return;
		}

		AudioStream audioStream = BuildAudioStream(audioFile);
		Music.Stream = audioStream;
		Music.Play();
	}


	private string GetRandomMusicFile()
	{
		GGLogger.DebugLogToFile("Searching for audio file to play...");

		List<string> files = [];
		string[] acceptedFileExtensions = [".mp3", ".wav"];//, ".ogg"];
        foreach (string extension in acceptedFileExtensions)
		{
			var audioFiles = Directory.GetFiles(SourceFolder, $"*{extension}").ToList();
			if(IncludeSharedFiles)
			{
				var sharedFiles = Directory.GetFiles("./custom/music", $"*{extension}");
				audioFiles.AddRange(sharedFiles);
			}
			files.AddRange(audioFiles);
		}

		if(files.Count == 0)
		{
			string logMessage = $"No audio files found in {SourceFolder}";
			if(IncludeSharedFiles)
			{
				logMessage += $" or ./custom/music";
			}
			GGLogger.DebugLogToFile(logMessage + ".");
			return string.Empty;
		}

		RandomNumberGenerator rng = new();
		int songIndex = rng.RandiRange(0, files.Count - 1);
		string result = files[songIndex];
		GGLogger.DebugLogToFile($"Returning file \"{result}\"");
		return result;
	}


	private AudioStream BuildAudioStream(string filePath)
	{
		try
		{
			GGLogger.DebugLogToFile($"Building audio stream from file {filePath}...");
			string extension = Path.GetExtension(filePath).ToLower();
			byte[] fileBytes = File.ReadAllBytes(filePath);
			switch(extension)
			{
				case ".mp3":
                    GGLogger.DebugLogToFile("Building MP3 stream");
                    return new AudioStreamMP3() { 
						Data = fileBytes
						, Loop = LoopMusic
					};

				case ".wav":
                    GGLogger.DebugLogToFile("Building WAV stream");
					return new AudioStreamWav()
					{
						Data = fileBytes,
						Format = AudioStreamWav.FormatEnum.Format16Bits,
						LoopMode = LoopMusic
							? AudioStreamWav.LoopModeEnum.Forward
							: AudioStreamWav.LoopModeEnum.Disabled,
						MixRate = GalaxyGauntlet.Common.Global.GetWAVSampleRate(filePath)
					};

				case ".ogg":
					GGLogger.DebugLogToFile("Building Ogg Vorbis stream");
					return new AudioStreamOggVorbis() { 
						ResourcePath = filePath 
						, Loop = LoopMusic
                    };

				default:
					GGLogger.DebugLogToFile($"File extension {extension} is not supported.");
					return null;
			}
		}
		catch(Exception error)
		{
			GGLogger.LogException($"Error occurred while building audio stream", error);
			return null;
		}
	}
}
