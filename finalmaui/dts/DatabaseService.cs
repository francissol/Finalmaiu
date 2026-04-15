using finalmaui.dts;
using SQLite;

public class DatabaseService
{
    private SQLiteAsyncConnection _db;
    async Task Init()
    {
        if (_db != null) return;
        _db = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "UserDb.db3"));
        await _db.CreateTableAsync<Empleado>();
    }
    public async Task<List<Empleado>> Get() { await Init(); return await _db.Table<Empleado>().ToListAsync(); }
    public async Task Save(Empleado e) { await Init(); await _db.InsertAsync(e); }
    public async Task Delete(Empleado e) { await Init(); await _db.DeleteAsync(e); }
}