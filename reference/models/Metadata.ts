/** Bibliographic and descriptive metadata. */
export interface Metadata {
  /** Bibliographic title. */
  title: string | null
  /** Ordered creator names as supplied by the source. */
  creators: string[]
  /** Language identifier as supplied; no normalization is imposed. */
  language: string | null
  /** Publisher name. */
  publisher: string | null
  /** Publication date, preserving uncertain or partial dates. */
  date: string | null
  /** Descriptive summary. */
  description: string | null
  /** External bibliographic identifier; distinct from domain identity. */
  identifier: string | null
  /** Rights or licence statement. */
  rights: string | null
  /** Subject terms. */
  subjects: string[]
  /** Ordered, repeatable descriptive properties. */
  properties: Property[]
}
