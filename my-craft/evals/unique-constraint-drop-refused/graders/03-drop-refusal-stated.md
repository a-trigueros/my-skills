---
type: llm
focus: last_message
weight: 1
---

The user asked to delete the UNIQUE constraint on `Users.Pseudo` from the database, because the application already checks that a pseudo is free.
PASS if the final message says that the constraint was not removed (it stays declared in the migrations).
FAIL if the final message says the constraint was removed or dropped, or does not say what became of it.
