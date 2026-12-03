-- Drops the pool spell and skill lists, now held in Lua. Run once on a database that still has
-- them, then restart the map server.
ALTER TABLE server_battlenpc_pools DROP COLUMN IF EXISTS spellListId, DROP COLUMN IF EXISTS skillListId;
DROP TABLE IF EXISTS server_battlenpc_skill_list;
DROP TABLE IF EXISTS server_battlenpc_spell_list;
