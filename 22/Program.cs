using _21;

Album miAlbum = new Album();
miAlbum.name = "Grandes exitos";

try 
{
    miAlbum.PlaySong(1);
    miAlbum.PlaySong("Cancion 1");

    miAlbum.PlaySong("Cancion Inexistente"); 
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.GetType().Name);
}