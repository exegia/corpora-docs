/** Discovery metadata from corpus manifests. */
export interface CorpusDescriptor {
  /** Manifest display name. */
  name: string | null
  /** Manifest description. */
  description: string | null
  /** Manifest language identifier. */
  language: string | null
  /** Extensible manifest type. */
  kind: CorpusType | null
  /** Source corpus version; distinct from crate version. */
  version: string | null
  /** Manifest licence statement. */
  licence: string | null
}
