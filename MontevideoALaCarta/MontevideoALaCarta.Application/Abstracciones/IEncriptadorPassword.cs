namespace MontevideoALaCarta.Application.Abstracciones
{
    public interface IEncriptadorPassword
    {
        string Hashear(string passwordPlana);
        bool Verificar(string passwordPlana, string passwordHash);
    }
}