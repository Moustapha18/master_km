using BlazorAppISIKM.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorAppISIKM.Service
{
    public interface IMemoireService
    {

        IEnumerable<Memoire> GetAllMemoires();
        void AddMemoire(Memoire memoire);
        void  UpdateMemoire(Memoire memoire);
        Memoire GetMemoireData(int IdM);
        void DeleteMemoire(int IdM);
    }
    public class MemoireService: IMemoireService
    {

    private BdMemoireContext _context;
    public MemoireService(BdMemoireContext context)
    {

        _context = context;
    }
    public IEnumerable<Memoire> GetAllMemoires()
    {
        try
        {
            return _context.Memoires.ToList();
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    //To Add new memoire record       
    public void AddMemoire(Memoire memoire)
    {
        try
        {
            _context.Memoires.Add(memoire);
            _context.SaveChanges();
        }
        catch
        {
            throw;
        }
    }

    //To Update the records of a par7cluar memoire      
    public void UpdateMemoire(Memoire memoire)
    {
        try
        {
            _context.Entry(memoire).State = EntityState.Modified;
            _context.SaveChanges();
        }
        catch
        {
            throw;
        }
    }
    //Get the details of a par7cular memoire      
    public Memoire GetMemoireData(int id)
    {
        try
        {
            Memoire memoire = _context.Memoires.Find(id);
            return memoire;
        }
        catch
        {
            throw;
        }
    }

    //To Delete the record of a par7cular employee             
    public void DeleteMemoire(int id)
    {
        try
        {
            Memoire memoire = _context.Memoires.Find(id);
            _context.Memoires.Remove(memoire);
            _context.SaveChanges();
        }
        catch
        {
            throw;
        }
    }

} 

}
