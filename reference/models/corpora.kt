import kotlinx.serialization.*
import kotlinx.serialization.json.JsonElement

@Serializable
data class AnnotatedCorpus(
    val `format_version`: String,
    val `corpus`: Corpus,
    val `annotations`: List<InlineAnnotation>,
)

@SerialName("block")
@Serializable
data class Block(
    val `id`: ULong,
    val `kind`: String,
    val `text`: String,
    val `metadata`: Metadata,
) : Node

@Serializable
data class CanonicalGraph(
    val `schemaVersion`: String,
    val `corpus`: Map<String, JsonElement>? = null,
    val `work`: Map<String, JsonElement>,
    val `edition`: Map<String, JsonElement>,
    val `sourceAsset`: Map<String, JsonElement>,
    val `nodes`: List<Map<String, JsonElement>>,
    val `fragments`: List<Map<String, JsonElement>>,
)

@Serializable
enum class CategoryType {
    @SerialName("biblical") Biblical,
    @SerialName("religious") Religious,
    @SerialName("literary") Literary,
    @SerialName("historical") Historical,
    @SerialName("paratext") Paratext
}

@Serializable
data class ConversionLog(
    val `step`: ConversionStepId,
    val `text`: String,
    val `tone`: LogTone,
)

@Serializable
enum class ConversionStatus {
    @SerialName("uploading") Uploading,
    @SerialName("queued") Queued,
    @SerialName("converting") Converting,
    @SerialName("validating") Validating,
    @SerialName("ready") Ready,
    @SerialName("success") Success,
    @SerialName("error") Error
}

@Serializable
data class ConversionStep(
    val `id`: ConversionStepId,
    val `title`: String,
    val `state`: ConversionStepState,
    val `logs`: List<ConversionLog>,
)

@Serializable
enum class ConversionStepId {
    @SerialName("receive") Receive,
    @SerialName("validate") Validate,
    @SerialName("convert") Convert,
    @SerialName("index") Index
}

@Serializable
enum class ConversionStepState {
    @SerialName("pending") Pending,
    @SerialName("active") Active,
    @SerialName("completed") Completed,
    @SerialName("failed") Failed
}

@Serializable
data class Corpus(
    val `id`: String,
    val `documents`: List<Document>,
    val `metadata`: Metadata,
    val `descriptor`: CorpusDescriptor,
)

@Serializable
data class CorpusCommit(
    val `id`: String,
    val `document_id`: String,
    val `sha`: String,
    val `message`: String,
    val `author_name`: String?,
    val `author_email`: String?,
    val `branch`: String?,
    val `committed_at`: String?,
)

@Serializable
data class CorpusDescriptor(
    val `name`: String?,
    val `description`: String?,
    val `language`: String?,
    val `kind`: CorpusType?,
    val `version`: String?,
    val `licence`: String?,
)

@Serializable
data class CorpusDocument(
    val `id`: String,
    val `project_id`: String,
    val `name`: String,
    val `source`: CorpusSource,
    val `path`: String,
    val `filename`: String?,
    val `job_id`: String?,
    val `uploaded_at`: String,
    val `corpus_type`: CorpusType?,
    val `source_format`: String?,
    val `licence`: String?,
    val `language`: String?,
    val `size_bytes`: Long?,
    val `docs_count`: Long?,
    val `nodes`: Long?,
    val `words`: Long?,
    val `status`: DocumentStatus?,
    val `converted_at`: String?,
    val `description`: String?,
    val `toc`: List<CorpusTocSection>?,
)

typealias CorpusId = String

@Serializable
data class CorpusIndex(
    val `toc`: JsonElement,
    val `sections`: IndexSections?,
    val `node_types`: List<NodeTypeCount>,
)

@Serializable
data class CorpusManifest(
    val `format`: String,
    val `name`: String,
    val `document_type`: DocumentType,
    val `document_type_version`: String,
    val `slot_type`: String,
    val `language`: String?,
    val `licence`: String?,
    val `source_format`: SourceFormat,
    val `source_sha256`: String,
    val `tei_sha256`: String,
    val `tools`: Map<String, String>,
)

@Serializable
data class CorpusPassage(
    val `ref`: String,
    val `text`: String,
    val `node`: Long?,
    val `tokens`: List<PassageToken>?,
)

@Serializable
data class CorpusReport(
    val `cache_key`: String,
    val `source_digest`: String,
    val `operation`: String,
    val `archive_base64`: String,
    val `validation_passed`: Boolean?,
)

@Serializable
enum class CorpusSource {
    @SerialName("upload") Upload,
    @SerialName("huggingface") Huggingface
}

@Serializable
data class CorpusTocSection(
    val `title`: String,
    val `nodes`: Long?,
    val `words`: Long?,
)

@Serializable
enum class CorpusType {
    @SerialName("text") Text,
    @SerialName("web") Web,
    @SerialName("parallel") Parallel,
    @SerialName("speech") Speech,
    @SerialName("docs") Docs
}

@Serializable
data class CorpusVersion(
    val `id`: String,
    val `label`: String,
    val `title`: String,
    val `at`: String,
    val `current`: Boolean,
    val `snapshot_key`: String?,
    val `files`: List<CorpusVersionFile>?,
    val `notes`: List<String>?,
)

@Serializable
data class CorpusVersionFile(
    val `path`: String,
    val `kind`: VersionFileKind,
)

@Serializable
data class Document(
    val `id`: String,
    val `title`: String?,
    val `children`: List<Node>,
    val `metadata`: Metadata,
    val `provenance`: List<Provenance>,
)

typealias DocumentId = String

@Serializable
enum class DocumentStatus {
    @SerialName("uploaded") Uploaded,
    @SerialName("converted") Converted
}

@Serializable
enum class DocumentType {
    @SerialName("book") Book,
    @SerialName("scripture") Scripture,
    @SerialName("document") Document,
    @SerialName("letter") Letter
}

typealias EpochMillis = Long

@Serializable
data class IndexItem(
    val `title`: String,
    val `ref`: String,
    val `otype`: String?,
    val `child_count`: Long?,
    val `nodes`: Long?,
    val `words`: Long?,
    val `truncated`: Boolean?,
    val `children`: List<SectionEntry>,
)

@Serializable
data class IndexSections(
    val `levels`: List<String>,
    val `items`: List<IndexItem>,
)

@Serializable
data class InlineAnnotation(
    val `target`: Reference,
    val `value`: InlineMarkup,
    val `provenance`: Provenance,
)

@Serializable
enum class InlineKind {
    @SerialName("emphasis") Emphasis,
    @SerialName("strong") Strong,
    @SerialName("quote") Quote,
    @SerialName("note") Note,
    @SerialName("reference") Reference,
    @SerialName("foreign") Foreign,
    @SerialName("term") Term,
    @SerialName("correction") Correction,
    @SerialName("supplied") Supplied,
    @SerialName("unclear") Unclear,
    @SerialName("other") Other
}

@Serializable
data class InlineMarkup(
    val `kind`: InlineKind,
    val `attributes`: List<Property>,
)

@Serializable
enum class JobStatus {
    @SerialName("queued") Queued,
    @SerialName("running") Running,
    @SerialName("succeeded") Succeeded,
    @SerialName("failed") Failed
}

@Serializable
data class JobStatusMessage(
    val `id`: String,
    val `source_format`: String,
    val `name`: String,
    val `display_name`: String?,
    val `status`: JobStatus,
    val `created_at`: Long,
    val `started_at`: Long?,
    val `finished_at`: Long?,
    val `error`: String?,
    val `logs`: List<String>,
    val `last_log`: String?,
    val `result_filename`: String,
    val `download_ready`: Boolean,
)

typealias Json = JsonElement

@Serializable
enum class LanguageType {
    @SerialName("hebrew") Hebrew,
    @SerialName("greek") Greek,
    @SerialName("syriac") Syriac,
    @SerialName("arabic") Arabic,
    @SerialName("aramaic") Aramaic,
    @SerialName("protoCuneiform") ProtoCuneiform,
    @SerialName("akkadian") Akkadian,
    @SerialName("ugaritic") Ugaritic,
    @SerialName("pali") Pali,
    @SerialName("latin") Latin,
    @SerialName("dutch") Dutch,
    @SerialName("french") French,
    @SerialName("italian") Italian,
    @SerialName("english") English
}

@Serializable
data class LibraryCorpus(
    val `uid`: String,
    val `name`: String,
    val `language`: String?,
    val `type`: String?,
    val `category`: String?,
    val `version`: String,
    val `available`: Boolean,
)

@Serializable
data class License(
    val `id`: String,
    val `title`: String,
    val `url`: String?,
    val `domain_content`: Boolean,
    val `domain_data`: Boolean,
    val `domain_software`: Boolean,
    val `family`: String?,
    val `maintainer`: String?,
    val `status`: LicenseStatus,
    val `is_generic`: Boolean,
    val `legacy_ids`: List<String>?,
    val `od_conformance`: LicenseConformance?,
    val `osd_conformance`: LicenseConformance?,
    val `full_text`: String?,
    val `created_at`: String,
    val `updated_at`: String?,
)

@Serializable
enum class LicenseConformance {
    @SerialName("not reviewed") NotReviewed,
    @SerialName("approved") Approved,
    @SerialName("rejected") Rejected
}

@Serializable
enum class LicenseStatus {
    @SerialName("active") Active,
    @SerialName("retired") Retired,
    @SerialName("superseded") Superseded
}

@Serializable
enum class LogTone {
    @SerialName("info") Info,
    @SerialName("success") Success,
    @SerialName("error") Error
}

@Serializable
data class Metadata(
    val `title`: String?,
    val `creators`: List<String>,
    val `language`: String?,
    val `publisher`: String?,
    val `date`: String?,
    val `description`: String?,
    val `identifier`: String?,
    val `rights`: String?,
    val `subjects`: List<String>,
    val `properties`: List<Property>,
)

@Serializable
sealed interface Node

typealias NodeId = ULong

@Serializable
data class NodeTypeCount(
    val `type`: String,
    val `count`: Long,
    val `avg_slots`: Double?,
    val `is_slot`: Boolean?,
)

@Serializable
data class Organization(
    val `id`: String,
    val `name`: String,
    val `website`: String?,
    val `created_at`: String,
)

@Serializable
data class PassageToken(
    val `text`: String,
    val `after`: String,
    val `node`: Long?,
)

@Serializable
data class Project(
    val `id`: String,
    val `name`: String,
    val `description`: String?,
    val `status`: ProjectStatus,
    val `type`: DocumentType?,
    val `language`: List<LanguageType>?,
    val `category`: CategoryType?,
    val `creator_id`: String,
    val `organization_id`: String?,
    val `created_at`: String,
    val `updated_at`: String,
)

@Serializable
data class ProjectCorpusLink(
    val `project_id`: String,
    val `corpus_id`: String,
    val `linked_at`: String,
)

@Serializable
data class ProjectLicense(
    val `project_id`: String,
    val `licence_id`: String,
    val `agreed_at`: String?,
    val `agreed_by_user_id`: String?,
)

@Serializable
enum class ProjectStatus {
    @SerialName("draft") Draft,
    @SerialName("started") Started,
    @SerialName("ready-for-review") ReadyForReview,
    @SerialName("published") Published,
    @SerialName("failed") Failed
}

@Serializable
data class Property(
    val `key`: String,
    val `value`: String,
)

@Serializable
data class Provenance(
    val `method`: String,
    val `agent`: String?,
    val `sources`: List<Source>,
    val `derived_from`: List<Reference>,
)

@Serializable
data class Reference(
    val `corpus`: String,
    val `document`: String,
    val `node`: ULong?,
    val `range`: TextRange?,
)

@SerialName("section")
@Serializable
data class Section(
    val `id`: ULong,
    val `kind`: String,
    val `title`: String?,
    val `children`: List<Node>,
    val `metadata`: Metadata,
) : Node

@Serializable
data class SectionEntry(
    val `title`: String,
    val `ref`: String,
    val `otype`: String?,
    val `child_count`: Long?,
    val `nodes`: Long?,
    val `words`: Long?,
    val `truncated`: Boolean?,
)

@Serializable
data class Source(
    val `locator`: String,
    val `description`: String?,
    val `format`: String?,
)

@Serializable
enum class SourceFormat {
    @SerialName("epub") Epub,
    @SerialName("html") Html,
    @SerialName("tei") Tei,
    @SerialName("pdf") Pdf,
    @SerialName("plain") Plain,
    @SerialName("tf_zip") TfZip,
    @SerialName("tei_zip") TeiZip
}

@Serializable
data class TeiCoverageVerdict(
    val `schema_version`: String,
    val `passed`: Boolean,
    val `source_sha256`: String,
    val `findings`: List<Map<String, JsonElement>>,
)

@Serializable
data class TextRange(
    val `start`: UInt,
    val `end`: UInt,
)

typealias Timestamp = String

@Serializable
data class Token(
    val `text`: String,
    val `after`: String,
)

@Serializable
data class User(
    val `id`: String,
    val `username`: String,
    val `email`: String,
    val `name`: String?,
    val `avatar_url`: String?,
    val `vocation`: String?,
    val `tradition`: String?,
    val `languages`: String?,
    val `affiliation`: String?,
    val `website`: String?,
    val `bio`: String?,
    val `created_at`: String,
    val `updated_at`: String?,
)

typealias Uuid = String

@Serializable
data class ValidationOutcome(
    val `status`: ValidationStatus,
    val `reasons`: List<String>?,
    val `stats`: Map<String, Long>?,
)

@Serializable
enum class ValidationStatus {
    @SerialName("running") Running,
    @SerialName("valid") Valid,
    @SerialName("invalid") Invalid,
    @SerialName("skipped") Skipped
}

@Serializable
enum class VersionFileKind {
    @SerialName("added") Added,
    @SerialName("modified") Modified,
    @SerialName("deleted") Deleted
}
