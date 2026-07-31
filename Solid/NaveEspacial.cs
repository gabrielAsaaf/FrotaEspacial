namespace Solid;

public abstract class NaveEspacial
{
    public string Nome { get; private set; }
    private int Combustivel { get; set; }
    
    public NaveEspacial(string nome)
    { 
        if (nome  == null || nome == "")
        {
            throw new ArgumentNullException(nameof(nome), "Voce deve preencher um nome");
        }
        else this.Nome = nome;
    }

    public virtual int Abastecer(int litros)
    {
        if (litros < 0)
        {
            return this.Combustivel;
        }
        else if (litros >= 100) this.Combustivel = 100;
        else this.Combustivel += litros;
        return this.Combustivel;
    }

    public virtual int NivelCombustivel()
    {
        return this.Combustivel;
    }

    public abstract void Decolar();
}