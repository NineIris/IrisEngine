mod logger;
mod scripting;
mod time;

fn main() {
    logger::log("Engine starting!");

    let runtime = scripting::ScriptRuntime::new();
    let _ = runtime.execute_file("src/main.lua");
}
