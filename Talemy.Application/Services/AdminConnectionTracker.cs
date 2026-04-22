namespace Talemy.Application.Services
{
    public class AdminConnectionTracker
    {
        private readonly Dictionary<int, int> _adminLoads = new();
        private readonly SemaphoreSlim _lock = new(1, 1);

        public async Task AdminConnectedAsync(int adminId)
        {
            await _lock.WaitAsync();
            try
            {
                if (!_adminLoads.ContainsKey(adminId))
                    _adminLoads[adminId] = 0;
            }
            finally { _lock.Release(); }
        }

        public async Task AdminDisconnectedAsync(int adminId)
        {
            await _lock.WaitAsync();
            try { _adminLoads.Remove(adminId); }
            finally { _lock.Release(); }
        }

        public async Task<int?> GetLeastLoadedAdminAsync()
        {
            await _lock.WaitAsync();
            try
            {
                if (_adminLoads.Count == 0) return null;
                return _adminLoads.OrderBy(x => x.Value).First().Key;
            }
            finally { _lock.Release(); }
        }

        public async Task IncrementLoadAsync(int adminId)
        {
            await _lock.WaitAsync();
            try
            {
                if (_adminLoads.ContainsKey(adminId))
                    _adminLoads[adminId]++;
            }
            finally { _lock.Release(); }
        }

        public async Task DecrementLoadAsync(int adminId)
        {
            await _lock.WaitAsync();
            try
            {
                if (_adminLoads.ContainsKey(adminId) && _adminLoads[adminId] > 0)
                    _adminLoads[adminId]--;
            }
            finally { _lock.Release(); }
        }

        public async Task<Dictionary<int, int>> GetAllAdminLoadsAsync()
        {
            await _lock.WaitAsync();
            try { return new Dictionary<int, int>(_adminLoads); }
            finally { _lock.Release(); }
        }

        public bool IsAdminOnline(int adminId) =>
            _adminLoads.ContainsKey(adminId);
    }
}