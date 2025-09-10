public class Fracao
{
  public int Numerador;
  public int Denominador;

  public Fracao(int num, int den)
  {
    ArgumentOutOfRangeException.ThrowIfZero(den);
    ArgumentOutOfRangeException.ThrowIfNegative(den);

    int mdc = MDC.CalcularMDC(num, den);
    num /= mdc;
    den /= mdc;
    this.Numerador = num;
    this.Denominador = den;
  }

  public Fracao(int num)
  {
    this.Numerador = num;
    this.Denominador = 1;
  }

  public Fracao(string fracao)
  {
    string[] partes = fracao.Split('/');
    int num = int.Parse(partes[0]);
    int den = int.Parse(partes[1]);

    int mdc = MDC.CalcularMDC(num, den);
    num /= mdc;
    den /= mdc;
    this.Numerador = num;
    this.Denominador = den;
  }

  public Fracao(double numero)
  {
    int sinal = Math.Sign(numero);
    numero = Math.Abs(numero);

    if (numero == 0)
    {
      Numerador = 0;
      Denominador = 1;
      return;
    }

    if (numero == Math.Floor(numero))
    {
      Numerador = sinal * (int)numero;
      Denominador = 1;
      return;
    }

    Denominador = 1;
    while (Math.Floor(numero) != numero)
    {
      numero *= 10;
      Denominador *= 10;
    }

    Numerador = sinal * (int)numero;

    int mdc = MDC.CalcularMDC(Numerador, Denominador);
    Numerador /= mdc;
    Denominador /= mdc;
  }

  public string Somar(int outroNumero)
  {
    int novoNumerador = Numerador + (outroNumero * this.Denominador);
    int novoDenominador = Denominador;

    int mdc = MDC.CalcularMDC(novoNumerador, novoDenominador);
    novoNumerador /= mdc;
    novoDenominador /= mdc;

    return $"{novoNumerador}/{novoDenominador}";
  }

  public static Fracao operator +(Fracao a, Fracao b)
  {
    int novoNumerador = (a.Numerador * b.Denominador) + (b.Numerador * a.Denominador);
    int novoDenominador = a.Denominador * b.Denominador;

    int mdc = MDC.CalcularMDC(novoNumerador, novoDenominador);
    novoNumerador /= mdc;
    novoDenominador /= mdc;

    a.Numerador = novoNumerador;
    a.Denominador = novoDenominador;

    return new Fracao(novoNumerador, novoDenominador);
  }

  public static Fracao operator +(Fracao a, int b)
  {
    return a + new Fracao(b);
  }

  public static Fracao operator +(int a, Fracao b)
  {
    return new Fracao(a) + b;
  }

  public static Fracao operator +(double a, Fracao b)
  {
    return new Fracao(a) + b;
  }

  public static Fracao operator +(Fracao a, double b)
  {
    return a + new Fracao(b);
  }

  public static Fracao operator +(Fracao a, string b)
  {
    return a + new Fracao(b);
  }

  public static Fracao operator +(string a, Fracao b)
  {
    return new Fracao(a) + b;
  }

  public static bool operator ==(Fracao a, Fracao b)
  {
    return a.Numerador == b.Numerador && a.Denominador == b.Denominador;
  }

  public static bool operator ==(Fracao a, int b)
  {
    return a == new Fracao(b);
  }

  public static bool operator ==(int a, Fracao b)
  {
    return new Fracao(a) == b;
  }

  public static bool operator !=(Fracao a, Fracao b)
  {
    return !(a == b);
  }

  public static bool operator !=(Fracao a, int b)
  {
    return !(a == b);
  }

  public static bool operator !=(int a, Fracao b)
  {
    return !(a == b);
  }

  public static bool operator <(Fracao a, Fracao b)
  {
    return (a.Numerador * b.Denominador) < (b.Numerador * a.Denominador);
  }

  public static bool operator >(Fracao a, Fracao b)
  {
    return b < a;
  }

  public static bool operator <=(Fracao a, Fracao b)
  {
    return !(b < a);
  }

  public static bool operator >=(Fracao a, Fracao b)
  {
    return !(a < b);
  }

  public override bool Equals(object? obj)
  {
    if (obj == null || GetType() != obj.GetType())
    {
      return false;
    }

    Fracao outra = (Fracao)obj;
    return Numerador == outra.Numerador && Denominador == outra.Denominador;
  }

  public override string ToString()
  {
    return $"{Numerador}/{Denominador}";
  }


  public bool IsPropria
  {
    get => Math.Abs(this.Numerador) < Math.Abs(this.Denominador);
  }

  public bool IsImpropria
  {
    get => Math.Abs(this.Numerador) > Math.Abs(this.Denominador);
  }

  public bool IsAparente
  {
    get => this.Numerador % this.Denominador == 0;
  }
  
  public bool IsUnitaria
  {
    get => this.Numerador == 1;
  }
}
