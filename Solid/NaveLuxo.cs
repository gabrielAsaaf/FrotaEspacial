namespace Solid;

public class NaveLuxo : NaveEspacial , ITeletransportavel
{
    public NaveLuxo(string nome) : base(nome)
    {
    }

    public override void Decolar()
    {
        Console.WriteLine("Nave de Luxo Decolou, ela é Muito chique e estilosa, decola tranquilamente com luzes e musica.");
    }

    public void Teletransporta(string destino)
    {
        Console.WriteLine("Teletransportou para comodidade dos passageiros");
    }
}