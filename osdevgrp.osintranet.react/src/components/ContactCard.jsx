import { Link } from 'react-router';
import Card from 'react-bootstrap/Card';

function ContactCard({ contact }) {
    return (
        <Card className='h-100'>
            <Card.Body>
                <Card.Title><Card.Link as={Link} to={`/contacts/details/${encodeURIComponent(contact.externalIdentifier)}`}>{contact.displayName}</Card.Link></Card.Title>
            </Card.Body>
        </Card>
    );
}

export default ContactCard;