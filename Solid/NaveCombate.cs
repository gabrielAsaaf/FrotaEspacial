namespace Solid;

public class NaveCombate : NaveEspacial
{
    public NaveCombate(string nome) : base(nome)
    {
    }

    public override void Decolar()
    {
        Console.WriteLine("Nave de Combate Decolou Armada, ela é Muito ágil, decola bruscamente");
    }
}