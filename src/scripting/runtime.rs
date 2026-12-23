use mlua::prelude::*;

pub struct ScriptRuntime {
    lua: Lua,
}

impl ScriptRuntime {
    pub fn new() -> Self {
        let lua = Lua::new();

        let iris = lua.create_table().unwrap();

        let log = lua
            .create_function(|_, message: String| {
                crate::logger::log(&message);
                Ok(())
            })
            .unwrap();

        iris.set("Log", log).unwrap();

        lua.globals().set("Iris", iris).unwrap();

        Self { lua }
    }

    pub fn execute_file(&self, path: &str) -> LuaResult<()> {
        let source = std::fs::read_to_string(path).map_err(|err| LuaError::external(err))?;

        self.lua.load(&source).set_name(path).exec()
    }
}
