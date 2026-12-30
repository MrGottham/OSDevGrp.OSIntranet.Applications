import { useContext, useState, useEffect } from 'react';
import { useErrorBoundary } from 'react-error-boundary';
import { ServiceContext } from '../contexts/ServiceContext';
import { HelperContext } from '../contexts/HelperContext';
import Row from 'react-bootstrap/Row';
import Col from 'react-bootstrap/Col';
import Loading from './Loading';
import ContactCard from './ContactCard';

function Contacts() {
    const { showBoundary } = useErrorBoundary();
    const contactService = useContext(ServiceContext).contactService;
    const staticTextHelper = useContext(HelperContext).staticTextHelper;
    const [content, setContent] = useState();

    useEffect(() => {
        let cancelled = false;
        async function fetchContent() {
            try {
                const json = await contactService.getContacts();
                if (!cancelled) {
                    setContent(json);
                }
            } catch (error) {
                if (!cancelled) {
                    showBoundary(error);
                }
            }
        }
        fetchContent();

        return () => {
            cancelled = true;
        };
    }, [contactService, showBoundary]);

    if (content === undefined) {
        return (
            <Loading />
        );
    }

    return (
        <>
            <Row>
                <Col xs={12} sm={12} md={12} lg={12} xl={12} xxl={12}>
                    <h1>{staticTextHelper.getContactsText(content.staticTexts)}</h1>
                </Col>
            </Row>
            {/* xl and xxl use 3 columns here, unlike Accountings, to match the PRD breakpoints. */}
            <Row xs={1} sm={1} md={2} lg={3} xl={3} xxl={3} className='g-3'>
                {content.contacts.map(contact => getContactContent(contact))}
            </Row>
        </>
    );

    function getContactContent(contact) {
        return (
            <Col key={contact.externalIdentifier}>
                <ContactCard contact={contact} />
            </Col>
        );
    }
}

export default Contacts;