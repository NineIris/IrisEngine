use crate::time;
use rich_rust::prelude::*;

static CONSOLE: std::sync::LazyLock<Console> = std::sync::LazyLock::new(Console::new);

pub fn log(text: &str) {
    CONSOLE.print(&format!(
        "{} | [bold #757575] IrisEngine[/] | {}",
        time::hms_time(),
        text
    ));
}
