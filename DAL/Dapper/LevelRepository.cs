using DAL.Repository;
using Dapper;
using Model.Model.GameLevel;
using NedoPacmanVuZ.Model.Entities;
using NedoPacmanVuZ.Model.Entities.Collectibles;
using NedoPacmanVuZ.Model.Entities.GhostBehavior;
using NedoPacmanVuZ.Model.Factories;
using NedoPacmanVuZ.Model.GameLevel;
using NedoPacmanVuZ.Model.GameLevel.NedoPacmanVuZ.Model.GameModes;
using Newtonsoft.Json;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace DAL.Dapper
{
    public class LevelRepository : ILevelRepository
    {
        private readonly IDapperContextProvider _contextProvider;
        private int _currentUserId;
        public void SetCurrentUserId(int userId)
        {
            _currentUserId = userId;
        }
        public LevelRepository(IDapperContextProvider contextProvider, int currentUserId)
        {
            _contextProvider = contextProvider ?? throw new ArgumentNullException(nameof(contextProvider));
            _currentUserId = currentUserId;
        }
        public IEnumerable<Level> ReadAll()
        {
            string sql = @"
                SELECT l.id as Id, l.name as Name, l.game_mode_id as GameModeId, COALESCE(p.is_passed, FALSE) as IsPassed
                FROM levels l
                LEFT JOIN user_progress p ON l.id = p.level_id AND p.user_id = @userId;";
            var dtos = _contextProvider.Connection.Query<LevelDbDto>(sql, new { userId = _currentUserId }, transaction: _contextProvider.Transaction);
            return dtos.Select(dto => {
                IGameMode mode = dto.GameModeId == "mode.annihilation" ? new AnnihilationGameMode() : new ClassicGameMode();
                return new Level(dto.Id, dto.Name, mode, dto.IsPassed);
            }).ToList();
        }

        public LevelDbDto GetRawLevelData(int levelId)
        {
            string sql = @"
                SELECT id as Id, raw_map as RawMap, cage_exit_x as CageExitX, cage_exit_y as CageExitY, 
                       cage_positions as CagePositions, ghost_settings as GhostSettings
                FROM levels WHERE id = @levelId;";
            return _contextProvider.Connection.QueryFirstOrDefault<LevelDbDto>(sql, new { levelId }, transaction: _contextProvider.Transaction);
        }
        public void Update(Level obj)
        {
            string sql = @"
                INSERT INTO user_progress (user_id, level_id, is_passed) 
                VALUES (@userId, @levelId, @isPassed)
                ON CONFLICT (user_id, level_id) 
                DO UPDATE SET is_passed = EXCLUDED.is_passed;";
            _contextProvider.Connection.Execute(sql, new { userId = _currentUserId, levelId = obj.Id, isPassed = obj.IsPassed }, transaction: _contextProvider.Transaction);
        }
        public void ResetAllProgress()
        {
            _contextProvider.Connection.Execute("DELETE FROM user_progress WHERE user_id = @userId;", new { userId = _currentUserId }, transaction: _contextProvider.Transaction);
        }
        public Level ReadById(int id) => ReadAll().FirstOrDefault(l => l.Id == id);
    }
}

