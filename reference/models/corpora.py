from typing import Literal, NotRequired, TypedDict

AnnotatedCorpus = TypedDict("AnnotatedCorpus", {
    "format_version": "str",
    "corpus": "Corpus",
    "annotations": "list[InlineAnnotation]",
})

Block = TypedDict("Block", {
    "id": "int",
    "kind": "str",
    "text": "str",
    "metadata": "Metadata",
})

CanonicalGraph = TypedDict("CanonicalGraph", {
    "schemaVersion": "str",
    "corpus": "NotRequired[dict[str, object] | None]",
    "work": "dict[str, object]",
    "edition": "dict[str, object]",
    "sourceAsset": "dict[str, object]",
    "nodes": "list[dict[str, object]]",
    "fragments": "list[dict[str, object]]",
})

type CategoryType = Literal["biblical", "religious", "literary", "historical", "paratext"]

ConversionLog = TypedDict("ConversionLog", {
    "step": "ConversionStepId",
    "text": "str",
    "tone": "LogTone",
})

type ConversionStatus = Literal["uploading", "queued", "converting", "validating", "ready", "success", "error"]

ConversionStep = TypedDict("ConversionStep", {
    "id": "ConversionStepId",
    "title": "str",
    "state": "ConversionStepState",
    "logs": "list[ConversionLog]",
})

type ConversionStepId = Literal["receive", "validate", "convert", "index"]

type ConversionStepState = Literal["pending", "active", "completed", "failed"]

Corpus = TypedDict("Corpus", {
    "id": "str",
    "documents": "list[Document]",
    "metadata": "Metadata",
    "descriptor": "CorpusDescriptor",
})

CorpusCommit = TypedDict("CorpusCommit", {
    "id": "str",
    "document_id": "str",
    "sha": "str",
    "message": "str",
    "author_name": "str | None",
    "author_email": "str | None",
    "branch": "str | None",
    "committed_at": "str | None",
})

CorpusDescriptor = TypedDict("CorpusDescriptor", {
    "name": "str | None",
    "description": "str | None",
    "language": "str | None",
    "kind": "CorpusType | None",
    "version": "str | None",
    "licence": "str | None",
})

CorpusDocument = TypedDict("CorpusDocument", {
    "id": "str",
    "project_id": "str",
    "name": "str",
    "source": "CorpusSource",
    "path": "str",
    "filename": "str | None",
    "job_id": "str | None",
    "uploaded_at": "str",
    "corpus_type": "CorpusType | None",
    "source_format": "str | None",
    "licence": "str | None",
    "language": "str | None",
    "size_bytes": "int | None",
    "docs_count": "int | None",
    "nodes": "int | None",
    "words": "int | None",
    "status": "DocumentStatus | None",
    "converted_at": "str | None",
    "description": "str | None",
    "toc": "list[CorpusTocSection] | None",
})

type CorpusId = str

CorpusIndex = TypedDict("CorpusIndex", {
    "toc": "object",
    "sections": "IndexSections | None",
    "node_types": "list[NodeTypeCount]",
})

CorpusManifest = TypedDict("CorpusManifest", {
    "format": "str",
    "name": "str",
    "document_type": "DocumentType",
    "document_type_version": "str",
    "slot_type": "str",
    "language": "str | None",
    "licence": "str | None",
    "source_format": "SourceFormat",
    "source_sha256": "str",
    "tei_sha256": "str",
    "tools": "dict[str, str]",
})

CorpusPassage = TypedDict("CorpusPassage", {
    "ref": "str",
    "text": "str",
    "node": "int | None",
    "tokens": "list[PassageToken] | None",
})

CorpusReport = TypedDict("CorpusReport", {
    "cache_key": "str",
    "source_digest": "str",
    "operation": "str",
    "archive_base64": "str",
    "validation_passed": "bool | None",
})

type CorpusSource = Literal["upload", "huggingface"]

CorpusTocSection = TypedDict("CorpusTocSection", {
    "title": "str",
    "nodes": "int | None",
    "words": "int | None",
})

type CorpusType = Literal["text", "web", "parallel", "speech", "docs"]

CorpusVersion = TypedDict("CorpusVersion", {
    "id": "str",
    "label": "str",
    "title": "str",
    "at": "str",
    "current": "bool",
    "snapshot_key": "str | None",
    "files": "list[CorpusVersionFile] | None",
    "notes": "list[str] | None",
})

CorpusVersionFile = TypedDict("CorpusVersionFile", {
    "path": "str",
    "kind": "VersionFileKind",
})

Document = TypedDict("Document", {
    "id": "str",
    "title": "str | None",
    "children": "list[Node]",
    "metadata": "Metadata",
    "provenance": "list[Provenance]",
})

type DocumentId = str

type DocumentStatus = Literal["uploaded", "converted"]

type DocumentType = Literal["book", "scripture", "document", "letter"]

type EpochMillis = int

IndexItem = TypedDict("IndexItem", {
    "title": "str",
    "ref": "str",
    "otype": "str | None",
    "child_count": "int | None",
    "nodes": "int | None",
    "words": "int | None",
    "truncated": "bool | None",
    "children": "list[SectionEntry]",
})

IndexSections = TypedDict("IndexSections", {
    "levels": "list[str]",
    "items": "list[IndexItem]",
})

InlineAnnotation = TypedDict("InlineAnnotation", {
    "target": "Reference",
    "value": "InlineMarkup",
    "provenance": "Provenance",
})

type InlineKind = Literal["emphasis", "strong", "quote", "note", "reference", "foreign", "term", "correction", "supplied", "unclear", "other"]

InlineMarkup = TypedDict("InlineMarkup", {
    "kind": "InlineKind",
    "attributes": "list[Property]",
})

type JobStatus = Literal["queued", "running", "succeeded", "failed"]

JobStatusMessage = TypedDict("JobStatusMessage", {
    "id": "str",
    "source_format": "str",
    "name": "str",
    "display_name": "str | None",
    "status": "JobStatus",
    "created_at": "int",
    "started_at": "int | None",
    "finished_at": "int | None",
    "error": "str | None",
    "logs": "list[str]",
    "last_log": "str | None",
    "result_filename": "str",
    "download_ready": "bool",
})

type Json = object

type LanguageType = Literal["hebrew", "greek", "syriac", "arabic", "aramaic", "protoCuneiform", "akkadian", "ugaritic", "pali", "latin", "dutch", "french", "italian", "english"]

LibraryCorpus = TypedDict("LibraryCorpus", {
    "uid": "str",
    "name": "str",
    "language": "str | None",
    "type": "str | None",
    "category": "str | None",
    "version": "str",
    "available": "bool",
})

License = TypedDict("License", {
    "id": "str",
    "title": "str",
    "url": "str | None",
    "domain_content": "bool",
    "domain_data": "bool",
    "domain_software": "bool",
    "family": "str | None",
    "maintainer": "str | None",
    "status": "LicenseStatus",
    "is_generic": "bool",
    "legacy_ids": "list[str] | None",
    "od_conformance": "LicenseConformance | None",
    "osd_conformance": "LicenseConformance | None",
    "full_text": "str | None",
    "created_at": "str",
    "updated_at": "str | None",
})

type LicenseConformance = Literal["not reviewed", "approved", "rejected"]

type LicenseStatus = Literal["active", "retired", "superseded"]

type LogTone = Literal["info", "success", "error"]

Metadata = TypedDict("Metadata", {
    "title": "str | None",
    "creators": "list[str]",
    "language": "str | None",
    "publisher": "str | None",
    "date": "str | None",
    "description": "str | None",
    "identifier": "str | None",
    "rights": "str | None",
    "subjects": "list[str]",
    "properties": "list[Property]",
})

type NodeId = int

NodeTypeCount = TypedDict("NodeTypeCount", {
    "type": "str",
    "count": "int",
    "avg_slots": "float | None",
    "is_slot": "bool | None",
})

Organization = TypedDict("Organization", {
    "id": "str",
    "name": "str",
    "website": "str | None",
    "created_at": "str",
})

PassageToken = TypedDict("PassageToken", {
    "text": "str",
    "after": "str",
    "node": "int | None",
})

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

ProjectCorpusLink = TypedDict("ProjectCorpusLink", {
    "project_id": "str",
    "corpus_id": "str",
    "linked_at": "str",
})

ProjectLicense = TypedDict("ProjectLicense", {
    "project_id": "str",
    "licence_id": "str",
    "agreed_at": "str | None",
    "agreed_by_user_id": "str | None",
})

type ProjectStatus = Literal["draft", "started", "ready-for-review", "published", "failed"]

Property = TypedDict("Property", {
    "key": "str",
    "value": "str",
})

Provenance = TypedDict("Provenance", {
    "method": "str",
    "agent": "str | None",
    "sources": "list[Source]",
    "derived_from": "list[Reference]",
})

Reference = TypedDict("Reference", {
    "corpus": "str",
    "document": "str",
    "node": "int | None",
    "range": "TextRange | None",
})

Section = TypedDict("Section", {
    "id": "int",
    "kind": "str",
    "title": "str | None",
    "children": "list[Node]",
    "metadata": "Metadata",
})

SectionEntry = TypedDict("SectionEntry", {
    "title": "str",
    "ref": "str",
    "otype": "str | None",
    "child_count": "int | None",
    "nodes": "int | None",
    "words": "int | None",
    "truncated": "bool | None",
})

Source = TypedDict("Source", {
    "locator": "str",
    "description": "str | None",
    "format": "str | None",
})

type SourceFormat = Literal["epub", "html", "tei", "pdf", "plain", "tf_zip", "tei_zip"]

TeiCoverageVerdict = TypedDict("TeiCoverageVerdict", {
    "schema_version": "str",
    "passed": "bool",
    "source_sha256": "str",
    "findings": "list[dict[str, object]]",
})

TextRange = TypedDict("TextRange", {
    "start": "int",
    "end": "int",
})

type Timestamp = str

Token = TypedDict("Token", {
    "text": "str",
    "after": "str",
})

User = TypedDict("User", {
    "id": "str",
    "username": "str",
    "email": "str",
    "name": "str | None",
    "avatar_url": "str | None",
    "vocation": "str | None",
    "tradition": "str | None",
    "languages": "str | None",
    "affiliation": "str | None",
    "website": "str | None",
    "bio": "str | None",
    "created_at": "str",
    "updated_at": "str | None",
})

type Uuid = str

ValidationOutcome = TypedDict("ValidationOutcome", {
    "status": "ValidationStatus",
    "reasons": "list[str] | None",
    "stats": "dict[str, int] | None",
})

type ValidationStatus = Literal["running", "valid", "invalid", "skipped"]

type VersionFileKind = Literal["added", "modified", "deleted"]

class TaggedSection(Section):
    type: Literal["section"]

class TaggedBlock(Block):
    type: Literal["block"]

type Node = TaggedSection | TaggedBlock
