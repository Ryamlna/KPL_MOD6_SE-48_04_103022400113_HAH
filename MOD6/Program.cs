using System;
using System.Diagnostics;
using System.Reflection;

class program
{
    public static void main()
    {
        try
        {
            SayaMusicUser user1 = new SayaMusicUser("Arya Maulana");
            SayaMusicTrack lagu1 = new SayaMusicTrack("Hindia - Evaluasi");
            lagu1.IncreasePlayCount(100);
            lagu1.PrintTrackDetails();

            SayaMusicTrack LaguError = new SayaMusicTrack(new string('A', 101));
            SayaMusicTrack lagu2 = new SayaMusicTrack("Test");
            for (int i = 0; i < 100; i++)
            {
                lagu2.IncreasePlayCount(int.MaxValue);

            }
       }
        catch (Exception e)
        {
            Console.WriteLine("Terjadi Error :" + e.Message);
        }
    }

}

class SayaMusicTrack
{
    private int id;
    public string title;
    private int playCount;


    public SayaMusicTrack(string title)
    {
        Debug.Assert(title != null, "Judul tidak boleh kosong");
        Debug.Assert(title.Length <= 200, "Judul Maksimal 200 Karakter");

        Random random = new Random();
        this.id = random.Next(1, 100);
        this.title = title;
        this.playCount = 0;
    }

    public void IncreasePlayCount(int count)
    {
        Debug.Assert(count <= 25000000, "Penambahan Maksimal 25 Juta" );

        try
        {
            checked
            {
                playCount += count;
            }
        }
        catch (OverflowException)
        {
            Console.WriteLine("Error");
        }
    }

    public int getPlayCount()
    {
        return playCount;
    }

    public void PrintTrackDetails()
    {
        Console.WriteLine("ID : " + id);
        Console.WriteLine("Judul : " + title);
        Console.WriteLine("Play Count : " + playCount);
    }
}

class SayaMusicUser
{
    private int id;
    public string Username;
    private List<SayaMusicTrack> UploadedTracks;

    public SayaMusicUser(string Username)
    {
        Debug.Assert(Username != null, "Nama tidak boleh kosong");
        Debug.Assert(Username.Length <= 100, "Nama Maksimal 100 Karakter");

        this.Username = Username;
    }

    public int GetTotalPlayCount()
    {
        int total = 0;
        foreach (var track in UploadedTracks)
        {
            total += track.getPlayCount();
        }

        return total;
    }

    public void AddTrack(SayaMusicTrack track)
    {
      if (track == null)
        {
            throw new ArgumentException("Track Tidak Boleh Kosong");
            UploadedTracks.Add(track);
        }
    }

    public void PrintAllTracks()
    {
        Console.WriteLine("Nama :" + Username);
    }

}

