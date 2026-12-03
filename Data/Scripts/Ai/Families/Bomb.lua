--[[
Bomb family. Below a quarter HP a bomb stops moving and plays its burst animation.
--]]
return Profile.define {
    onHp = {
        [25] = function(self)
            self:push("Hold", { channels = { "Move" } })
            self:animate(0x11000105)
        end,
    },
}
