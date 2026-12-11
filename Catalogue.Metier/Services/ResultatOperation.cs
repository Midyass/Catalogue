namespace Catalogue.Metier.Services
{
    public class ResultatOperation
    {
        public ResultatOperation(bool succes, string message)
        {
            Succes = succes;
            Message = message;
        }

        public bool Succes { get; }
        public string Message { get; }
    }
}
