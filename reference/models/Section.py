Section = TypedDict("Section", {
    "id": "int",
    "kind": "str",
    "title": "str | None",
    "children": "list[Node]",
    "metadata": "Metadata",
})
