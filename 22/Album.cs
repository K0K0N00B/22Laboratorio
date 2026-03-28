namespace _21;

public class Album
{
    public string name;
    public string[] songNames = { "Cancion 1", "Cancion 2", "Cancion 3" };

    public void PlaySong(int indice)
    {
        if (indice < 0 || indice >= songNames.Length)
        {
            throw new IndexOutOfRangeException();
        }

        Console.WriteLine("Reproduciendo: " + songNames[indice]);
    }

    public void PlaySong(string nombreCancion)
    {
        bool existe = false;

        foreach (string cancion in songNames)
        {
            if (cancion == nombreCancion)
            {
                existe = true;
                break;
            }
        }

        if (existe)
        {
            Console.WriteLine("Reproduciendo: " + nombreCancion);
        }
        else
        {
            throw new ArgumentOutOfRangeException();
        }
    }
}