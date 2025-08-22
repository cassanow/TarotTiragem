using Tarot.Models;

namespace Tarot.Interface;

public interface ITiragemService
{
    Task<List<Carta>> GetCartas();
}