#nullable enable
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

using CorpusId = string;

using DocumentId = string;

using NodeId = ulong;

using Uuid = string;

using Timestamp = string;

using EpochMillis = long;

using Json = System.Text.Json.JsonElement;

public record AnnotatedCorpus
{
    [JsonPropertyName("format_version")]
    public required string @format_version { get; init; }
    [JsonPropertyName("corpus")]
    public required Corpus @corpus { get; init; }
    [JsonPropertyName("annotations")]
    public required List<InlineAnnotation> @annotations { get; init; }
}

public record Block : Node
{
    [JsonPropertyName("id")]
    public required ulong @id { get; init; }
    [JsonPropertyName("kind")]
    public required string @kind { get; init; }
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("metadata")]
    public required Metadata @metadata { get; init; }
}

public record CanonicalGraph
{
    [JsonPropertyName("schemaVersion")]
    public required string @schema_version { get; init; }
    [JsonPropertyName("corpus")]
    public Dictionary<string, JsonElement>? @corpus { get; init; }
    [JsonPropertyName("work")]
    public required Dictionary<string, JsonElement> @work { get; init; }
    [JsonPropertyName("edition")]
    public required Dictionary<string, JsonElement> @edition { get; init; }
    [JsonPropertyName("sourceAsset")]
    public required Dictionary<string, JsonElement> @source_asset { get; init; }
    [JsonPropertyName("nodes")]
    public required List<Dictionary<string, JsonElement>> @nodes { get; init; }
    [JsonPropertyName("fragments")]
    public required List<Dictionary<string, JsonElement>> @fragments { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<CategoryType>))]
public enum CategoryType
{
    [JsonStringEnumMemberName("biblical")] Biblical,
    [JsonStringEnumMemberName("religious")] Religious,
    [JsonStringEnumMemberName("literary")] Literary,
    [JsonStringEnumMemberName("historical")] Historical,
    [JsonStringEnumMemberName("paratext")] Paratext
}

public record ConversionLog
{
    [JsonPropertyName("step")]
    public required ConversionStepId @step { get; init; }
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("tone")]
    public required LogTone @tone { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<ConversionStatus>))]
public enum ConversionStatus
{
    [JsonStringEnumMemberName("uploading")] Uploading,
    [JsonStringEnumMemberName("queued")] Queued,
    [JsonStringEnumMemberName("converting")] Converting,
    [JsonStringEnumMemberName("validating")] Validating,
    [JsonStringEnumMemberName("ready")] Ready,
    [JsonStringEnumMemberName("success")] Success,
    [JsonStringEnumMemberName("error")] Error
}

public record ConversionStep
{
    [JsonPropertyName("id")]
    public required ConversionStepId @id { get; init; }
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("state")]
    public required ConversionStepState @state { get; init; }
    [JsonPropertyName("logs")]
    public required List<ConversionLog> @logs { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<ConversionStepId>))]
public enum ConversionStepId
{
    [JsonStringEnumMemberName("receive")] Receive,
    [JsonStringEnumMemberName("validate")] Validate,
    [JsonStringEnumMemberName("convert")] Convert,
    [JsonStringEnumMemberName("index")] Index
}

[JsonConverter(typeof(JsonStringEnumConverter<ConversionStepState>))]
public enum ConversionStepState
{
    [JsonStringEnumMemberName("pending")] Pending,
    [JsonStringEnumMemberName("active")] Active,
    [JsonStringEnumMemberName("completed")] Completed,
    [JsonStringEnumMemberName("failed")] Failed
}

public record Corpus
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("documents")]
    public required List<Document> @documents { get; init; }
    [JsonPropertyName("metadata")]
    public required Metadata @metadata { get; init; }
    [JsonPropertyName("descriptor")]
    public required CorpusDescriptor @descriptor { get; init; }
}

public record CorpusCommit
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("document_id")]
    public required string @document_id { get; init; }
    [JsonPropertyName("sha")]
    public required string @sha { get; init; }
    [JsonPropertyName("message")]
    public required string @message { get; init; }
    [JsonPropertyName("author_name")]
    public required string? @author_name { get; init; }
    [JsonPropertyName("author_email")]
    public required string? @author_email { get; init; }
    [JsonPropertyName("branch")]
    public required string? @branch { get; init; }
    [JsonPropertyName("committed_at")]
    public required string? @committed_at { get; init; }
}

public record CorpusDescriptor
{
    [JsonPropertyName("name")]
    public required string? @name { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("kind")]
    public required CorpusType? @kind { get; init; }
    [JsonPropertyName("version")]
    public required string? @version { get; init; }
    [JsonPropertyName("licence")]
    public required string? @licence { get; init; }
}

public record CorpusDocument
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("project_id")]
    public required string @project_id { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("source")]
    public required CorpusSource @source { get; init; }
    [JsonPropertyName("path")]
    public required string @path { get; init; }
    [JsonPropertyName("filename")]
    public required string? @filename { get; init; }
    [JsonPropertyName("job_id")]
    public required string? @job_id { get; init; }
    [JsonPropertyName("uploaded_at")]
    public required string @uploaded_at { get; init; }
    [JsonPropertyName("corpus_type")]
    public required CorpusType? @corpus_type { get; init; }
    [JsonPropertyName("source_format")]
    public required string? @source_format { get; init; }
    [JsonPropertyName("licence")]
    public required string? @licence { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("size_bytes")]
    public required long? @size_bytes { get; init; }
    [JsonPropertyName("docs_count")]
    public required long? @docs_count { get; init; }
    [JsonPropertyName("nodes")]
    public required long? @nodes { get; init; }
    [JsonPropertyName("words")]
    public required long? @words { get; init; }
    [JsonPropertyName("status")]
    public required DocumentStatus? @status { get; init; }
    [JsonPropertyName("converted_at")]
    public required string? @converted_at { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("toc")]
    public required List<CorpusTocSection>? @toc { get; init; }
}

public record CorpusIndex
{
    [JsonPropertyName("toc")]
    public required JsonElement @toc { get; init; }
    [JsonPropertyName("sections")]
    public required IndexSections? @sections { get; init; }
    [JsonPropertyName("node_types")]
    public required List<NodeTypeCount> @node_types { get; init; }
}

public record CorpusManifest
{
    [JsonPropertyName("format")]
    public required string @format { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("document_type")]
    public required DocumentType @document_type { get; init; }
    [JsonPropertyName("document_type_version")]
    public required string @document_type_version { get; init; }
    [JsonPropertyName("slot_type")]
    public required string @slot_type { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("licence")]
    public required string? @licence { get; init; }
    [JsonPropertyName("source_format")]
    public required SourceFormat @source_format { get; init; }
    [JsonPropertyName("source_sha256")]
    public required string @source_sha256 { get; init; }
    [JsonPropertyName("tei_sha256")]
    public required string @tei_sha256 { get; init; }
    [JsonPropertyName("tools")]
    public required Dictionary<string, string> @tools { get; init; }
}

public record CorpusPassage
{
    [JsonPropertyName("ref")]
    public required string @ref { get; init; }
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("node")]
    public required long? @node { get; init; }
    [JsonPropertyName("tokens")]
    public required List<PassageToken>? @tokens { get; init; }
}

public record CorpusReport
{
    [JsonPropertyName("cache_key")]
    public required string @cache_key { get; init; }
    [JsonPropertyName("source_digest")]
    public required string @source_digest { get; init; }
    [JsonPropertyName("operation")]
    public required string @operation { get; init; }
    [JsonPropertyName("archive_base64")]
    public required string @archive_base64 { get; init; }
    [JsonPropertyName("validation_passed")]
    public required bool? @validation_passed { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<CorpusSource>))]
public enum CorpusSource
{
    [JsonStringEnumMemberName("upload")] Upload,
    [JsonStringEnumMemberName("huggingface")] Huggingface
}

public record CorpusTocSection
{
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("nodes")]
    public required long? @nodes { get; init; }
    [JsonPropertyName("words")]
    public required long? @words { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<CorpusType>))]
public enum CorpusType
{
    [JsonStringEnumMemberName("text")] Text,
    [JsonStringEnumMemberName("web")] Web,
    [JsonStringEnumMemberName("parallel")] Parallel,
    [JsonStringEnumMemberName("speech")] Speech,
    [JsonStringEnumMemberName("docs")] Docs
}

public record CorpusVersion
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("label")]
    public required string @label { get; init; }
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("at")]
    public required string @at { get; init; }
    [JsonPropertyName("current")]
    public required bool @current { get; init; }
    [JsonPropertyName("snapshot_key")]
    public required string? @snapshot_key { get; init; }
    [JsonPropertyName("files")]
    public required List<CorpusVersionFile>? @files { get; init; }
    [JsonPropertyName("notes")]
    public required List<string>? @notes { get; init; }
}

public record CorpusVersionFile
{
    [JsonPropertyName("path")]
    public required string @path { get; init; }
    [JsonPropertyName("kind")]
    public required VersionFileKind @kind { get; init; }
}

public record Document
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("title")]
    public required string? @title { get; init; }
    [JsonPropertyName("children")]
    public required List<Node> @children { get; init; }
    [JsonPropertyName("metadata")]
    public required Metadata @metadata { get; init; }
    [JsonPropertyName("provenance")]
    public required List<Provenance> @provenance { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<DocumentStatus>))]
public enum DocumentStatus
{
    [JsonStringEnumMemberName("uploaded")] Uploaded,
    [JsonStringEnumMemberName("converted")] Converted
}

[JsonConverter(typeof(JsonStringEnumConverter<DocumentType>))]
public enum DocumentType
{
    [JsonStringEnumMemberName("book")] Book,
    [JsonStringEnumMemberName("scripture")] Scripture,
    [JsonStringEnumMemberName("document")] Document,
    [JsonStringEnumMemberName("letter")] Letter
}

public record IndexItem
{
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("ref")]
    public required string @ref { get; init; }
    [JsonPropertyName("otype")]
    public required string? @otype { get; init; }
    [JsonPropertyName("child_count")]
    public required long? @child_count { get; init; }
    [JsonPropertyName("nodes")]
    public required long? @nodes { get; init; }
    [JsonPropertyName("words")]
    public required long? @words { get; init; }
    [JsonPropertyName("truncated")]
    public required bool? @truncated { get; init; }
    [JsonPropertyName("children")]
    public required List<SectionEntry> @children { get; init; }
}

public record IndexSections
{
    [JsonPropertyName("levels")]
    public required List<string> @levels { get; init; }
    [JsonPropertyName("items")]
    public required List<IndexItem> @items { get; init; }
}

public record InlineAnnotation
{
    [JsonPropertyName("target")]
    public required Reference @target { get; init; }
    [JsonPropertyName("value")]
    public required InlineMarkup @value { get; init; }
    [JsonPropertyName("provenance")]
    public required Provenance @provenance { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<InlineKind>))]
public enum InlineKind
{
    [JsonStringEnumMemberName("emphasis")] Emphasis,
    [JsonStringEnumMemberName("strong")] Strong,
    [JsonStringEnumMemberName("quote")] Quote,
    [JsonStringEnumMemberName("note")] Note,
    [JsonStringEnumMemberName("reference")] Reference,
    [JsonStringEnumMemberName("foreign")] Foreign,
    [JsonStringEnumMemberName("term")] Term,
    [JsonStringEnumMemberName("correction")] Correction,
    [JsonStringEnumMemberName("supplied")] Supplied,
    [JsonStringEnumMemberName("unclear")] Unclear,
    [JsonStringEnumMemberName("other")] Other
}

public record InlineMarkup
{
    [JsonPropertyName("kind")]
    public required InlineKind @kind { get; init; }
    [JsonPropertyName("attributes")]
    public required List<Property> @attributes { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<JobStatus>))]
public enum JobStatus
{
    [JsonStringEnumMemberName("queued")] Queued,
    [JsonStringEnumMemberName("running")] Running,
    [JsonStringEnumMemberName("succeeded")] Succeeded,
    [JsonStringEnumMemberName("failed")] Failed
}

public record JobStatusMessage
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("source_format")]
    public required string @source_format { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("display_name")]
    public required string? @display_name { get; init; }
    [JsonPropertyName("status")]
    public required JobStatus @status { get; init; }
    [JsonPropertyName("created_at")]
    public required long @created_at { get; init; }
    [JsonPropertyName("started_at")]
    public required long? @started_at { get; init; }
    [JsonPropertyName("finished_at")]
    public required long? @finished_at { get; init; }
    [JsonPropertyName("error")]
    public required string? @error { get; init; }
    [JsonPropertyName("logs")]
    public required List<string> @logs { get; init; }
    [JsonPropertyName("last_log")]
    public required string? @last_log { get; init; }
    [JsonPropertyName("result_filename")]
    public required string @result_filename { get; init; }
    [JsonPropertyName("download_ready")]
    public required bool @download_ready { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<LanguageType>))]
public enum LanguageType
{
    [JsonStringEnumMemberName("hebrew")] Hebrew,
    [JsonStringEnumMemberName("greek")] Greek,
    [JsonStringEnumMemberName("syriac")] Syriac,
    [JsonStringEnumMemberName("arabic")] Arabic,
    [JsonStringEnumMemberName("aramaic")] Aramaic,
    [JsonStringEnumMemberName("protoCuneiform")] ProtoCuneiform,
    [JsonStringEnumMemberName("akkadian")] Akkadian,
    [JsonStringEnumMemberName("ugaritic")] Ugaritic,
    [JsonStringEnumMemberName("pali")] Pali,
    [JsonStringEnumMemberName("latin")] Latin,
    [JsonStringEnumMemberName("dutch")] Dutch,
    [JsonStringEnumMemberName("french")] French,
    [JsonStringEnumMemberName("italian")] Italian,
    [JsonStringEnumMemberName("english")] English
}

public record LibraryCorpus
{
    [JsonPropertyName("uid")]
    public required string @uid { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("type")]
    public required string? @type { get; init; }
    [JsonPropertyName("category")]
    public required string? @category { get; init; }
    [JsonPropertyName("version")]
    public required string @version { get; init; }
    [JsonPropertyName("available")]
    public required bool @available { get; init; }
}

public record License
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("url")]
    public required string? @url { get; init; }
    [JsonPropertyName("domain_content")]
    public required bool @domain_content { get; init; }
    [JsonPropertyName("domain_data")]
    public required bool @domain_data { get; init; }
    [JsonPropertyName("domain_software")]
    public required bool @domain_software { get; init; }
    [JsonPropertyName("family")]
    public required string? @family { get; init; }
    [JsonPropertyName("maintainer")]
    public required string? @maintainer { get; init; }
    [JsonPropertyName("status")]
    public required LicenseStatus @status { get; init; }
    [JsonPropertyName("is_generic")]
    public required bool @is_generic { get; init; }
    [JsonPropertyName("legacy_ids")]
    public required List<string>? @legacy_ids { get; init; }
    [JsonPropertyName("od_conformance")]
    public required LicenseConformance? @od_conformance { get; init; }
    [JsonPropertyName("osd_conformance")]
    public required LicenseConformance? @osd_conformance { get; init; }
    [JsonPropertyName("full_text")]
    public required string? @full_text { get; init; }
    [JsonPropertyName("created_at")]
    public required string @created_at { get; init; }
    [JsonPropertyName("updated_at")]
    public required string? @updated_at { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<LicenseConformance>))]
public enum LicenseConformance
{
    [JsonStringEnumMemberName("not reviewed")] NotReviewed,
    [JsonStringEnumMemberName("approved")] Approved,
    [JsonStringEnumMemberName("rejected")] Rejected
}

[JsonConverter(typeof(JsonStringEnumConverter<LicenseStatus>))]
public enum LicenseStatus
{
    [JsonStringEnumMemberName("active")] Active,
    [JsonStringEnumMemberName("retired")] Retired,
    [JsonStringEnumMemberName("superseded")] Superseded
}

[JsonConverter(typeof(JsonStringEnumConverter<LogTone>))]
public enum LogTone
{
    [JsonStringEnumMemberName("info")] Info,
    [JsonStringEnumMemberName("success")] Success,
    [JsonStringEnumMemberName("error")] Error
}

public record Metadata
{
    [JsonPropertyName("title")]
    public required string? @title { get; init; }
    [JsonPropertyName("creators")]
    public required List<string> @creators { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("publisher")]
    public required string? @publisher { get; init; }
    [JsonPropertyName("date")]
    public required string? @date { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("identifier")]
    public required string? @identifier { get; init; }
    [JsonPropertyName("rights")]
    public required string? @rights { get; init; }
    [JsonPropertyName("subjects")]
    public required List<string> @subjects { get; init; }
    [JsonPropertyName("properties")]
    public required List<Property> @properties { get; init; }
}

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Section), "section")]
[JsonDerivedType(typeof(Block), "block")]
public abstract record Node;

public record NodeTypeCount
{
    [JsonPropertyName("type")]
    public required string @type { get; init; }
    [JsonPropertyName("count")]
    public required long @count { get; init; }
    [JsonPropertyName("avg_slots")]
    public required double? @avg_slots { get; init; }
    [JsonPropertyName("is_slot")]
    public required bool? @is_slot { get; init; }
}

public record Organization
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("website")]
    public required string? @website { get; init; }
    [JsonPropertyName("created_at")]
    public required string @created_at { get; init; }
}

public record PassageToken
{
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("after")]
    public required string @after { get; init; }
    [JsonPropertyName("node")]
    public required long? @node { get; init; }
}

public record Project
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("status")]
    public required ProjectStatus @status { get; init; }
    [JsonPropertyName("type")]
    public required DocumentType? @type { get; init; }
    [JsonPropertyName("language")]
    public required List<LanguageType>? @language { get; init; }
    [JsonPropertyName("category")]
    public required CategoryType? @category { get; init; }
    [JsonPropertyName("creator_id")]
    public required string @creator_id { get; init; }
    [JsonPropertyName("organization_id")]
    public required string? @organization_id { get; init; }
    [JsonPropertyName("created_at")]
    public required string @created_at { get; init; }
    [JsonPropertyName("updated_at")]
    public required string @updated_at { get; init; }
}

public record ProjectCorpusLink
{
    [JsonPropertyName("project_id")]
    public required string @project_id { get; init; }
    [JsonPropertyName("corpus_id")]
    public required string @corpus_id { get; init; }
    [JsonPropertyName("linked_at")]
    public required string @linked_at { get; init; }
}

public record ProjectLicense
{
    [JsonPropertyName("project_id")]
    public required string @project_id { get; init; }
    [JsonPropertyName("licence_id")]
    public required string @licence_id { get; init; }
    [JsonPropertyName("agreed_at")]
    public required string? @agreed_at { get; init; }
    [JsonPropertyName("agreed_by_user_id")]
    public required string? @agreed_by_user_id { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<ProjectStatus>))]
public enum ProjectStatus
{
    [JsonStringEnumMemberName("draft")] Draft,
    [JsonStringEnumMemberName("started")] Started,
    [JsonStringEnumMemberName("ready-for-review")] ReadyForReview,
    [JsonStringEnumMemberName("published")] Published,
    [JsonStringEnumMemberName("failed")] Failed
}

public record Property
{
    [JsonPropertyName("key")]
    public required string @key { get; init; }
    [JsonPropertyName("value")]
    public required string @value { get; init; }
}

public record Provenance
{
    [JsonPropertyName("method")]
    public required string @method { get; init; }
    [JsonPropertyName("agent")]
    public required string? @agent { get; init; }
    [JsonPropertyName("sources")]
    public required List<Source> @sources { get; init; }
    [JsonPropertyName("derived_from")]
    public required List<Reference> @derived_from { get; init; }
}

public record Reference
{
    [JsonPropertyName("corpus")]
    public required string @corpus { get; init; }
    [JsonPropertyName("document")]
    public required string @document { get; init; }
    [JsonPropertyName("node")]
    public required ulong? @node { get; init; }
    [JsonPropertyName("range")]
    public required TextRange? @range { get; init; }
}

public record Section : Node
{
    [JsonPropertyName("id")]
    public required ulong @id { get; init; }
    [JsonPropertyName("kind")]
    public required string @kind { get; init; }
    [JsonPropertyName("title")]
    public required string? @title { get; init; }
    [JsonPropertyName("children")]
    public required List<Node> @children { get; init; }
    [JsonPropertyName("metadata")]
    public required Metadata @metadata { get; init; }
}

public record SectionEntry
{
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("ref")]
    public required string @ref { get; init; }
    [JsonPropertyName("otype")]
    public required string? @otype { get; init; }
    [JsonPropertyName("child_count")]
    public required long? @child_count { get; init; }
    [JsonPropertyName("nodes")]
    public required long? @nodes { get; init; }
    [JsonPropertyName("words")]
    public required long? @words { get; init; }
    [JsonPropertyName("truncated")]
    public required bool? @truncated { get; init; }
}

public record Source
{
    [JsonPropertyName("locator")]
    public required string @locator { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("format")]
    public required string? @format { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<SourceFormat>))]
public enum SourceFormat
{
    [JsonStringEnumMemberName("epub")] Epub,
    [JsonStringEnumMemberName("html")] Html,
    [JsonStringEnumMemberName("tei")] Tei,
    [JsonStringEnumMemberName("pdf")] Pdf,
    [JsonStringEnumMemberName("plain")] Plain,
    [JsonStringEnumMemberName("tf_zip")] TfZip,
    [JsonStringEnumMemberName("tei_zip")] TeiZip
}

public record TeiCoverageVerdict
{
    [JsonPropertyName("schema_version")]
    public required string @schema_version { get; init; }
    [JsonPropertyName("passed")]
    public required bool @passed { get; init; }
    [JsonPropertyName("source_sha256")]
    public required string @source_sha256 { get; init; }
    [JsonPropertyName("findings")]
    public required List<Dictionary<string, JsonElement>> @findings { get; init; }
}

public record TextRange
{
    [JsonPropertyName("start")]
    public required uint @start { get; init; }
    [JsonPropertyName("end")]
    public required uint @end { get; init; }
}

public record Token
{
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("after")]
    public required string @after { get; init; }
}

public record User
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("username")]
    public required string @username { get; init; }
    [JsonPropertyName("email")]
    public required string @email { get; init; }
    [JsonPropertyName("name")]
    public required string? @name { get; init; }
    [JsonPropertyName("avatar_url")]
    public required string? @avatar_url { get; init; }
    [JsonPropertyName("vocation")]
    public required string? @vocation { get; init; }
    [JsonPropertyName("tradition")]
    public required string? @tradition { get; init; }
    [JsonPropertyName("languages")]
    public required string? @languages { get; init; }
    [JsonPropertyName("affiliation")]
    public required string? @affiliation { get; init; }
    [JsonPropertyName("website")]
    public required string? @website { get; init; }
    [JsonPropertyName("bio")]
    public required string? @bio { get; init; }
    [JsonPropertyName("created_at")]
    public required string @created_at { get; init; }
    [JsonPropertyName("updated_at")]
    public required string? @updated_at { get; init; }
}

public record ValidationOutcome
{
    [JsonPropertyName("status")]
    public required ValidationStatus @status { get; init; }
    [JsonPropertyName("reasons")]
    public required List<string>? @reasons { get; init; }
    [JsonPropertyName("stats")]
    public required Dictionary<string, long>? @stats { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<ValidationStatus>))]
public enum ValidationStatus
{
    [JsonStringEnumMemberName("running")] Running,
    [JsonStringEnumMemberName("valid")] Valid,
    [JsonStringEnumMemberName("invalid")] Invalid,
    [JsonStringEnumMemberName("skipped")] Skipped
}

[JsonConverter(typeof(JsonStringEnumConverter<VersionFileKind>))]
public enum VersionFileKind
{
    [JsonStringEnumMemberName("added")] Added,
    [JsonStringEnumMemberName("modified")] Modified,
    [JsonStringEnumMemberName("deleted")] Deleted
}
