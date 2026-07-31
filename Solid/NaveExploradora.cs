namespace Solid;

public class NaveExploradora : NaveEspacial , ITeletransportavel
{
    public NaveExploradora(string nome) : base(nome)
    {
    }

    public override void Decolar()
    {
        Console.WriteLine("Nave Exploradora Decolou, ela é Muito exploradora, decola em velocidade exploradora.");
    }

    public void Teletransporta(string destino)
    {
        Console.WriteLine("Teletransportou para Explorar mais rapido.");
    }
}