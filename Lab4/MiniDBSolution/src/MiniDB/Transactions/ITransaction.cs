namespace MiniDB.Transactions
{
    public interface ITransaction
    {
        void Commit();
        void Rollback();
    }
}
