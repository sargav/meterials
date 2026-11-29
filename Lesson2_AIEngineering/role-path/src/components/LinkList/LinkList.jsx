import LinkItem from '../LinkItem/LinkItem.jsx'
import './LinkList.css'

export default function LinkList({ topic }) {
  return (
    <section className="link-list">
      <h2 className="link-list__title">חומרי לימוד: {topic.title}</h2>
      <ul className="link-list__items">
        {topic.links.map((link) => (
          <LinkItem key={link.id} link={link} />
        ))}
      </ul>
    </section>
  )
}
