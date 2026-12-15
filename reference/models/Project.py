Project = TypedDict("Project", {
    "id": "str",
    "name": "str",
    "description": "str | None",
    "status": "ProjectStatus",
    "type": "DocumentType | None",
    "language": "list[LanguageType] | None",
    "category": "CategoryType | None",
    "creator_id": "str",
    "organization_id": "str | None",
    "created_at": "str",
    "updated_at": "str",
})
