using System.IO;
using System.Text.Json;

namespace Generator
{
    class Program
    {
        private const string OutputFolder = "Test/Facepunch.Steamworks/Generated/Interfaces";

        public static SteamApiDefinition Definitions;

		static void Main( string[] args )
        {
            var content = File.ReadAllText( "steam_sdk/steam_api.json" );
            var def = JsonSerializer.Deserialize<SteamApiDefinition>( content );

			Definitions = def;

			var generator = new CodeWriter( def );

            if (!Directory.Exists(OutputFolder)) 
            {
                Directory.CreateDirectory(OutputFolder);
            }

            generator.ToFolder( "Test/Facepunch.Steamworks/Generated/" );
        }
    }
}


