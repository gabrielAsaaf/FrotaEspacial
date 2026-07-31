namespace Solid;

public class NaveCarga : NaveEspacial
{
    public NaveCarga(string nome) : base(nome)
    {
    }

    public override void Decolar()
    {
        Console.WriteLine("Nave de Carga Decolou levando um monte de coisa, ela é pesada, decola devagar");
    }
}