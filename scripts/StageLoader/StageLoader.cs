using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GalaxyGauntlet.scripts
{
    public static partial class LevelLoader
    {
        private static byte[] _fileBytes;

        private static int _currentIndex = 0;

        public static string GetLevelName(string filePath)
        {
            try
            {
                _currentIndex = 0;
                _fileBytes = File.ReadAllBytes(filePath);
                bool doContinue = true;
                string result = Path.GetFileNameWithoutExtension(filePath);
                while(doContinue)
                {
                    string sectionHeader = GetSectionHeader();
                    if(sectionHeader == "TITL")
                    {
                        result = GetMapTitle();
                        break;
                    }

                    int length = GetSectionLength();
                    _currentIndex += length;
                }
                return result;
            }
            catch(Exception e)
            {
                GGLogger.LogException($"Error occurred while getting level name from {filePath}", e);
                return string.Empty;
            }
        }


        public static void LoadLevel(string filePath)
        {
            try
            {
                GGLogger.LogToFile($"Loading level file {filePath}");
                InitializeValues();
                _fileBytes = File.ReadAllBytes(filePath);
                bool doContinue = true;
                while(doContinue)
                {
                    int length = 0;
                    string sectionHeader = GetSectionHeader();
                    GGLogger.DebugLogToFile($"Section header {sectionHeader} found.");
                    switch (sectionHeader)
                    {
                        // Ignore following strings
                        case "CC2M": // File version
                        case "LOCK": 
                        case "AUTH": // Author
                        case "NOTE": // Notes
                        case "KEY": // ??
                        case "REPL": // Replay
                        case "PRPL": // Packed Replay
                        case "VERS": // Editor version
                            // Ignore
                            GGLogger.DebugLogToFile($"Ignoring header.");
                            length = GetSectionLength();
                            _currentIndex += length;
                            break;

                        case "TITL":
                            GameData.Level.Name = GetMapTitle();
                            break;

                        case "CLUE":
                            GetHint();
                            break;

                        case "OPTN":
                            LoadOptions();
                            break;

                        case "MAP":
                            break;

                        case "PACK":
                            LoadPACKStage();
                            GameData.Map.PopulateFromFileBytes2();
                            break;

                        case "END":
                            doContinue = false;
                            break;

                        default:
                            GGLogger.LogToFile($"Unrecognized file header {sectionHeader}");
                            doContinue = false;
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                GGLogger.LogException($"Error processing file at byte {_currentIndex + 1}", e);
            }
        }


        private static void InitializeValues()
        {
            GameData.Map.Reset();
            _fileBytes = [];
            _currentIndex = 0;
        }

        #region Section Methods

        private static string GetSectionHeader()
        {
            byte[] headerBytes = GetNextBytes(4);
            string result = ConvertToString(headerBytes);
            result = result.Trim();
            return result;
        }


        private static int GetSectionLength()
        {
            byte[] lengthBytes = GetNextBytes(4);
            int sectionLength = ConvertToInt(lengthBytes);
            return sectionLength;
        }


        private static string GetMapTitle()
        {
            int titleLength = GetSectionLength();
            byte[] titleBytes = GetNextBytes(titleLength);
            string title = ConvertToString(titleBytes).Trim('\0');
            return title;
        }


        private static void GetHint()
        {
            int hintLength = GetSectionLength();
            byte[] hintBytes = GetNextBytes(hintLength);
            string hint = ConvertToString(hintBytes);
            if(false == string.IsNullOrEmpty(hint))
            {
                hint = hint.Replace("\r\n", " ");
            }
            GGLogger.DebugLogToFile($"Level hint: {hint}");
            GameData.Level.Hint = hint;
        }


        private static void LoadOptions()
        {
            try
            {
                GGLogger.DebugLogToFile("Processing level OPTN segment...");
                int optionLength = GetSectionLength();
                byte[] optionBytes = GetNextBytes(optionLength);
                byte[] timeBytes = optionBytes.SkipAndTake(0, 2);
                GameData.Map.TimeLimit = ConvertToInt(timeBytes);
                GGLogger.LogToFile($"Level timer: {GameData.Map.TimeLimit}");
                GGLogger.DebugLogToFile("Successfully processed map OPTN segment.");
            }
            catch(Exception error)
            {
                GGLogger.LogException("Error occurred while processing map OPTN segment", error);
            }
        }

        #endregion


        #region File Read Methods


        private static T[] SkipAndTake<T>(this T[] input, int skip, int take)
        {
            return input.Skip(skip).Take(take).ToArray();
        }


        private static List<T> SkipAndTake<T>(this List<T> input, int skip, int take)
        {
            return input.Skip(skip).Take(take).ToList();
        }


        private static void DebugPrintArray(byte[] input)
        {
            if(false == GGLogger.DebugMode)
            {
                return;
            }

            string print = input.Select(e => $"{e:x2}").ToArray().Join(", ");
            GGLogger.DebugLogToFile(print);
        }


        private static byte PeekByte()
        {
            return _fileBytes[_currentIndex];
        }


        private static byte ReadByte()
        {
            byte result = PeekByte();
            _currentIndex++;
            return result;
        }


        private static byte[] GetNextBytes(int count)
        {
            byte[] result = _fileBytes.SkipAndTake(_currentIndex, count);
            _currentIndex += count;
            return result;
        }


        private static string ConvertToString(byte[] input)
        {
            return Encoding.ASCII.GetString(input);
        }


        private static int ConvertToInt(byte[] input, bool reverseEndianness = false)
        {
            if(reverseEndianness)
            {
                input = ReverseEndianness(input);
            }
            if(input.Length == 2)
            {
                return BitConverter.ToInt16(input);
            }
            return BitConverter.ToInt32(input);
        }


        private static byte[] ReverseEndianness(byte[] bytes)
        {
            byte[] result = bytes.Reverse().ToArray();
            return result;            
        }

        #endregion
    }
}
